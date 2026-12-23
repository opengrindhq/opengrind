/**
 * @param {string} s
 * @return {number[]}
 */
function partitionLabels(s) {
    const sizes = [];
    let start = 0;
    while (start < s.length) {
        let end = start;
        let i = start;
        while (i <= end) {
            // Every copy of this letter has to fall inside the piece.
            const ch = s[i];
            const last = s.lastIndexOf(ch);
            end = Math.max(end, last);
            i++;
        }
        sizes.push(end - start + 1);
        start = end + 1;
    }
    return sizes;
}
