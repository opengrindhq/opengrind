/**
 * @param {string} s
 * @param {number} k
 * @param {string} fill
 * @return {string[]}
 */
function divideString(s, k, fill) {
    const pad = (k - (s.length % k)) % k;
    const padded = s + fill.repeat(pad);
    const groups = [];
    for (let i = 0; i < padded.length; i += k) {
        groups.push(padded.slice(i, i + k));
    }
    return groups;
}
