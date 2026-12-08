/**
 * @param {string} s
 * @return {number[]}
 */
function partitionLabels(s) {
    const last = {};
    for (let i = 0; i < s.length; i++) {
        last[s[i]] = i;
    }
    const sizes = [];
    let start = 0, reach = 0;
    for (let i = 0; i < s.length; i++) {
        reach = Math.max(reach, last[s[i]]);
        if (i === reach) {
            sizes.push(i - start + 1);
            start = i + 1;
        }
    }
    return sizes;
}
