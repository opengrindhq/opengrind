/**
 * @param {string} s
 * @param {number[][]} shifts
 * @return {string}
 */
function shiftingLetters(s, shifts) {
    const chars = s.split("");
    for (const [start, end, direction] of shifts) {
        const step = direction === 1 ? 1 : -1;
        for (let i = start; i <= end; i++) {
            const letter = (chars[i].charCodeAt(0) - 97 + step + 26) % 26;
            chars[i] = String.fromCharCode(97 + letter);
        }
    }
    return chars.join("");
}
