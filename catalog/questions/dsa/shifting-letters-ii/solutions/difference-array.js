/**
 * @param {string} s
 * @param {number[][]} shifts
 * @return {string}
 */
function shiftingLetters(s, shifts) {
    const n = s.length;
    const changes = new Array(n + 1).fill(0);
    for (const [start, end, direction] of shifts) {
        const step = direction === 1 ? 1 : -1;
        changes[start] += step;
        changes[end + 1] -= step;
    }
    const out = [];
    let net = 0;
    for (let i = 0; i < n; i++) {
        net += changes[i];
        const letter = (((s.charCodeAt(i) - 97 + net) % 26) + 26) % 26;
        out.push(String.fromCharCode(97 + letter));
    }
    return out.join("");
}
