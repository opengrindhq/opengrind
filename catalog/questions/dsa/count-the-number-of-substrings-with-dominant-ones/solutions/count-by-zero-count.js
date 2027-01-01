/**
 * @param {string} s
 * @return {number}
 */
function numberOfSubstrings(s) {
    const n = s.length;
    const zerosAt = [];
    for (let i = 0; i < n; i++) {
        if (s[i] === '0') zerosAt.push(i);
    }
    const m = zerosAt.length;
    zerosAt.push(n); // sentinel, so the zero after the last one is always there
    let total = 0;
    let k = 0; // index in zerosAt of the first zero at or after the start
    for (let start = 0; start < n; start++) {
        const room = n - start; // characters from the start to the end of s
        for (let z = 0; k + z <= m; z++) {
            const reach = z === 0 ? start : zerosAt[k + z - 1]; // first end that gives z zeros
            const shortest = z + z * z; // z zeros, and the z * z ones they need
            const enough = start + shortest - 1; // first end that makes it long enough
            const first = Math.max(reach, enough);
            if (shortest > room) break; // more zeros need an even longer substring
            const last = zerosAt[k + z] - 1; // the next zero ends this group
            const found = Math.max(0, last - first + 1);
            total += found;
        }
        if (s[start] === '0') k++;
    }
    return total;
}
