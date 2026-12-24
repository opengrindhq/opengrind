/**
 * @param {string} queryIP
 * @return {string}
 */
function validIPAddress(queryIP) {
    // Splitting keeps empty parts, so a trailing separator still counts as a part.
    const parts = queryIP.split(".");
    if (parts.length === 4) {
        let valid = true;
        for (const part of parts) {
            const isNumber = /^[0-9]{1,3}$/.test(part);
            const noExtraZero = part === "0" || !part.startsWith("0");
            const inRange = isNumber && Number(part) <= 255;
            if (!(isNumber && noExtraZero && inRange)) {
                valid = false;
                break;
            }
        }
        if (valid) return "IPv4";
    }

    const hexDigits = "0123456789abcdefABCDEF";
    const groups = queryIP.split(":");
    if (groups.length === 8) {
        let valid = true;
        for (const group of groups) {
            const lengthOk = group.length >= 1 && group.length <= 4;
            const allHex = [...group].every((c) => hexDigits.includes(c));
            if (!(lengthOk && allHex)) {
                valid = false;
                break;
            }
        }
        if (valid) return "IPv6";
    }
    return "Neither";
}
