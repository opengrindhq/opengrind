/**
 * @param {string} text
 * @return {number}
 */
function distinctEchoSubstrings(text) {
    // Both moduli and the base keep every product below 2^53, so the numbers stay exact.
    const M1 = 67108859, M2 = 33554393, B = 131;
    const n = text.length;
    const h1 = new Array(n + 1).fill(0), h2 = new Array(n + 1).fill(0);
    const p1 = new Array(n + 1).fill(1), p2 = new Array(n + 1).fill(1);
    for (let k = 0; k < n; k++) {
        const code = text.charCodeAt(k);
        h1[k + 1] = (h1[k] * B + code) % M1;
        h2[k + 1] = (h2[k] * B + code) % M2;
        p1[k + 1] = (p1[k] * B) % M1;
        p2[k + 1] = (p2[k] * B) % M2;
    }
    const seen = new Set();
    for (let half = 1; half <= Math.floor(n / 2); half++) {
        let run = 0;
        for (let j = 0; j + half < n; j++) {
            const ahead = j + half;
            if (text[j] === text[ahead]) {
                run++;
                if (run >= half) {
                    const start = j - half + 1, length = 2 * half, end = start + length;
                    // The echo's hash: everything up to its end, less the front before it pushed along `length` places.
                    const front1 = (h1[start] * p1[length]) % M1;
                    const front2 = (h2[start] * p2[length]) % M2;
                    const a = (h1[end] - front1 + M1) % M1;
                    const b = (h2[end] - front2 + M2) % M2;
                    seen.add(a * M2 + b);
                }
            } else {
                run = 0;
            }
        }
    }
    return seen.size;
}
