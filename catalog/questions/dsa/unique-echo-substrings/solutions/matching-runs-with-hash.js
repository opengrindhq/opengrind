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
            if (text[j] === text[j + half]) {
                run++;
                if (run >= half) {
                    const start = j - half + 1, end = start + 2 * half;
                    const a = (((h1[end] - h1[start] * p1[2 * half]) % M1) + M1) % M1;
                    const b = (((h2[end] - h2[start] * p2[2 * half]) % M2) + M2) % M2;
                    seen.add(a * M2 + b);
                }
            } else {
                run = 0;
            }
        }
    }
    return seen.size;
}
