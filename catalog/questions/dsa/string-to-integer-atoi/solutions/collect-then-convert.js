/**
 * @param {string} s
 * @return {number}
 */
function myAtoi(s) {
    let i = 0;
    const n = s.length;
    while (i < n && s[i] === " ") i++;
    let sign = 1;
    const digits = [];
    if (i < n && (s[i] === "+" || s[i] === "-")) {
        sign = s[i] === "-" ? -1 : 1;
        i++;
    }
    while (i < n && s[i] >= "0" && s[i] <= "9") {
        digits.push(s[i]);
        i++;
    }
    if (digits.length === 0) return 0;
    // Exact up to 2^53, and a rounded number is far past the range anyway.
    const number = Number(digits.join(""));
    if (number === 0) return 0; // -1 * 0 would be -0
    const answer = Math.max(-2147483648, Math.min(sign * number, 2147483647));
    return answer;
}
