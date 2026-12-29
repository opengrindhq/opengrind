/**
 * @param {string} s
 * @param {number} k
 * @param {string} fill
 * @return {string[]}
 */
function divideString(s, k, fill) {
    const groups = [];
    let rest = s;
    while (rest.length > 0) {
        let group = rest.slice(0, k);
        // Everything after the group becomes a new string.
        rest = rest.slice(group.length);
        const missing = k - group.length;
        group += fill.repeat(missing);
        groups.push(group);
    }
    return groups;
}
