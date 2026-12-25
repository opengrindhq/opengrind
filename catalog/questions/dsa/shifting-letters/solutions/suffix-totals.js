/**
 * @param {string} s
 * @param {number[]} shifts
 * @return {string}
 */
function shiftingLetters(s, shifts) {
    const out = s.split("");
    let total = 0;
    for (let i = out.length - 1; i >= 0; i--) {
        // Letter i is moved by every shift from index i onward.
        const full = total + shifts[i];
        total = full % 26;
        out[i] = String.fromCharCode(97 + (s.charCodeAt(i) - 97 + total) % 26);
    }
    return out.join("");
}
