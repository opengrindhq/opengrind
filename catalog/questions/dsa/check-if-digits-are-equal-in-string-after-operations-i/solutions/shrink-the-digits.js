/**
 * @param {string} s
 * @return {boolean}
 */
function hasSameDigits(s) {
    const d = [];
    for (const c of s) d.push(c.charCodeAt(0) - 48);
    while (d.length > 2) {
        // Each d[i] reads d[i + 1] before that one is overwritten, so the update runs in place.
        for (let i = 0; i + 1 < d.length; i++) d[i] = (d[i] + d[i + 1]) % 10;
        d.pop();
    }
    return d[0] === d[1];
}
