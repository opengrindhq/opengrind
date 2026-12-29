/**
 * @param {string} s
 * @param {number} k
 * @param {string} fill
 * @return {string[]}
 */
function divideString(s, k, fill) {
    const leftover = s.length % k;
    // The outer % k turns a whole extra group of k into 0.
    const pad = (k - leftover) % k;
    const padded = s + fill.repeat(pad);
    const groups = [];
    for (let i = 0; i < padded.length; i += k) {
        const group = padded.slice(i, i + k);
        groups.push(group);
    }
    return groups;
}
