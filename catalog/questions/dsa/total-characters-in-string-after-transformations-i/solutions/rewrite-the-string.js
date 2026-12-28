/**
 * @param {string} s
 * @param {number} t
 * @return {number}
 */
function lengthAfterTransformations(s, t) {
    const MOD = 1000000007;
    let now = s.split("");
    let size = 0;
    for (let step = 1; step <= t; step++) {
        const after = [];
        size = 0;
        for (let i = 0; i < now.length; i++) {
            const letter = now[i];
            if (letter === "z") {
                after.push("a");
                after.push("b");
            } else {
                after.push(String.fromCharCode(letter.charCodeAt(0) + 1));
            }
            size = after.length;
        }
        // Every letter changed at once, so the new string replaces the old one whole.
        now = after;
    }
    return size % MOD;
}
