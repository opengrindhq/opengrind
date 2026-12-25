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
        const past = end + 1; // the first letter after the range
        changes[start] += step;
        changes[past] -= step;
    }
    const out = [];
    let net = 0;
    for (let i = 0; i < n; i++) {
        net += changes[i];
        const place = s.charCodeAt(i) - 97;
        const moved = place + net;
        const letter = ((moved % 26) + 26) % 26; // % can be negative here, so add 26 and wrap again
        out.push(String.fromCharCode(97 + letter));
    }
    return out.join("");
}
