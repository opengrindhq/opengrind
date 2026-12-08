/**
 * @param {string} s
 * @return {number}
 */
function myAtoi(s) {
    let i = 0;
    const n = s.length;
    while (i < n && s[i] === " ") i++;
    let sign = 1;
    if (i < n && (s[i] === "+" || s[i] === "-")) {
        if (s[i] === "-") sign = -1;
        i++;
    }
    let value = 0;
    while (i < n && s[i] >= "0" && s[i] <= "9") {
        // Capping at 2^31 keeps the value small and still gives the right clamp at the end.
        value = Math.min(value * 10 + (s.charCodeAt(i) - 48), 2147483648);
        i++;
    }
    if (value === 0) return 0;
    return Math.max(-2147483648, Math.min(sign * value, 2147483647));
}
