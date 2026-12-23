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
    const cap = 2147483648;
    let value = 0;
    while (i < n && s[i] >= "0" && s[i] <= "9") {
        const digit = s.charCodeAt(i) - 48;
        const grown = value * 10 + digit;
        // Past the cap the answer is settled, so the exact number no longer matters.
        value = Math.min(grown, cap);
        i++;
    }
    if (value === 0) return 0; // -1 * 0 would be -0
    const answer = Math.max(-cap, Math.min(sign * value, cap - 1));
    return answer;
}
