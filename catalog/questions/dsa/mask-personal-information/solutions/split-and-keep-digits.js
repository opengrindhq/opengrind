/**
 * @param {string} s
 * @return {string}
 */
function maskPersonalInfo(s) {
    if (s.includes("@")) {
        const lower = s.toLowerCase();
        const at = lower.indexOf("@");
        const name = lower.slice(0, at);
        const domain = lower.slice(at + 1);
        return name[0] + "*****" + name[name.length - 1] + "@" + domain;
    }
    const digits = s.replace(/\D/g, "");
    const prefix = digits.length > 10 ? "+" + "*".repeat(digits.length - 10) + "-" : "";
    return prefix + "***-***-" + digits.slice(-4);
}
