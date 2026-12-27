/**
 * @param {string} s
 * @return {string}
 */
function maskPersonalInfo(s) {
    if (s.includes("@")) {
        const lower = s.toLowerCase(); // lowercase first, so the domain changes too
        const at = lower.indexOf("@");
        const name = lower.slice(0, at);
        const domain = lower.slice(at + 1);
        return name[0] + "*****" + name[name.length - 1] + "@" + domain;
    }
    const digits = s.replace(/\D/g, "");
    const codeLength = digits.length - 10; // the digits in front of the local number
    const prefix = codeLength > 0 ? "+" + "*".repeat(codeLength) + "-" : "";
    return prefix + "***-***-" + digits.slice(-4);
}
