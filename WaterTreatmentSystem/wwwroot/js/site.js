// نظام إدارة محطات معالجة المياه — سلوكيات الواجهة
// لا توجد سكربتات مضمّنة في الصفحات (متوافق مع سياسة CSP الصارمة)، كل السلوك هنا عبر data-attributes.
(function () {
    "use strict";

    // ───── رسائل التنبيه المنبثقة ─────
    document.querySelectorAll(".toast").forEach(function (el) {
        bootstrap.Toast.getOrCreateInstance(el, { delay: 5000 }).show();
    });

    // ───── نافذة تأكيد موحّدة لأي نموذج يحمل data-confirm ─────
    var confirmModalEl = document.getElementById("confirmModal");
    var pendingForm = null;
    if (confirmModalEl) {
        var confirmModal = bootstrap.Modal.getOrCreateInstance(confirmModalEl);
        var msgEl = confirmModalEl.querySelector("[data-confirm-message]");
        var titleEl = confirmModalEl.querySelector("[data-confirm-title]");
        var okBtn = confirmModalEl.querySelector("[data-confirm-ok]");

        document.addEventListener("submit", function (e) {
            var form = e.target;
            if (!(form instanceof HTMLFormElement) || !form.hasAttribute("data-confirm")) return;
            if (form.dataset.confirmed === "1") return;

            e.preventDefault();
            pendingForm = form;
            msgEl.textContent = form.getAttribute("data-confirm");
            titleEl.textContent = form.getAttribute("data-confirm-title") || "تأكيد العملية";
            okBtn.textContent = form.getAttribute("data-confirm-ok") || "نعم، احذف";
            confirmModal.show();
        });

        okBtn.addEventListener("click", function () {
            if (!pendingForm) return;
            pendingForm.dataset.confirmed = "1";
            okBtn.disabled = true;
            pendingForm.submit();
        });

        confirmModalEl.addEventListener("hidden.bs.modal", function () {
            okBtn.disabled = false;
            pendingForm = null;
        });
    }

    // ───── منع الإرسال المزدوج للنماذج ─────
    document.addEventListener("submit", function (e) {
        var form = e.target;
        if (e.defaultPrevented || !(form instanceof HTMLFormElement)) return;
        if (window.jQuery && jQuery(form).data("validator") && !jQuery(form).valid()) return;
        var btn = form.querySelector("button[type=submit][data-loading]");
        if (btn) {
            setTimeout(function () {
                btn.disabled = true;
                btn.innerHTML = '<span class="spinner-border spinner-border-sm" aria-hidden="true"></span> ' + btn.getAttribute("data-loading");
            }, 0);
        }
    });

    // ───── تذكّر التبويب النشط عبر رابط الصفحة (#quality, #components, #maintenance) ─────
    var tabs = document.querySelectorAll('[data-bs-toggle="tab"]');
    if (tabs.length) {
        // الألواح معرّفاتها pane-xxx والرابط يحمل #xxx فقط، حتى لا يقفز المتصفح إلى منتصف الصفحة
        var hash = window.location.hash.replace(/^#/, "");
        if (/^[a-z]+$/.test(hash)) {
            var target = document.querySelector('[data-bs-toggle="tab"][data-bs-target="#pane-' + hash + '"]');
            if (target) bootstrap.Tab.getOrCreateInstance(target).show();
        }
        tabs.forEach(function (t) {
            t.addEventListener("shown.bs.tab", function (ev) {
                var name = ev.target.getAttribute("data-bs-target").replace("#pane-", "#");
                history.replaceState(null, "", name);
            });
        });
    }

    // ───── إرسال فلاتر قائمة المحطات تلقائياً عند تغيير القائمة المنسدلة ─────
    document.querySelectorAll("select[data-autosubmit]").forEach(function (s) {
        s.addEventListener("change", function () { s.form.submit(); });
    });

    // ───── نافذة إعادة تعيين كلمة المرور (صفحة المستخدمين) ─────
    var resetModal = document.getElementById("resetPasswordModal");
    if (resetModal) {
        resetModal.addEventListener("show.bs.modal", function (ev) {
            var trigger = ev.relatedTarget;
            resetModal.querySelector("input[name=id]").value = trigger.getAttribute("data-user-id");
            resetModal.querySelector("[data-user-email]").textContent = trigger.getAttribute("data-user-email");
            resetModal.querySelector("input[name=newPassword]").value = "";
        });
        resetModal.addEventListener("shown.bs.modal", function () {
            resetModal.querySelector("input[name=newPassword]").focus();
        });
    }

    // ───── معاينة مباشرة لنتيجة التحليل المخبري ─────
    var preview = document.getElementById("wq-preview");
    if (preview) {
        var f = function (id) { var el = document.getElementById(id); return el && el.value !== "" ? parseFloat(el.value) : NaN; };
        var limits = {
            tds: parseFloat(preview.dataset.maxTds),
            phMin: parseFloat(preview.dataset.minPh),
            phMax: parseFloat(preview.dataset.maxPh),
            turb: parseFloat(preview.dataset.maxTurb)
        };
        var outRej = preview.querySelector("[data-lp-rejection]");
        var outStatus = preview.querySelector("[data-lp-status]");

        var update = function () {
            var tin = f("TdsInlet"), tout = f("TdsOutlet"), ph = f("Ph"), turb = f("Turbidity");
            outRej.textContent = (!isNaN(tin) && !isNaN(tout) && tin > 0) ? (((tin - tout) / tin) * 100).toFixed(2) + "%" : "—";

            if ([tout, ph, turb].some(isNaN)) {
                outStatus.className = "status status-muted";
                outStatus.textContent = "أكمل القراءات";
                return;
            }
            var issues = [];
            if (tout > limits.tds) issues.push("TDS");
            if (ph < limits.phMin || ph > limits.phMax) issues.push("pH");
            if (turb > limits.turb) issues.push("العكارة");

            if (issues.length === 0) {
                outStatus.className = "status status-ok";
                outStatus.textContent = "مطابقة للمواصفات";
            } else {
                outStatus.className = "status status-danger";
                outStatus.textContent = "خارج المواصفة: " + issues.join("، ");
            }
        };
        ["TdsInlet", "TdsOutlet", "Ph", "Turbidity"].forEach(function (id) {
            var el = document.getElementById(id);
            if (el) el.addEventListener("input", update);
        });
        update();
    }
})();
