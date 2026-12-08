/**
 * @param {string} s
 * @return {number}
 */
function minLength(s) {
    const kept = [];
    for (const ch of s) {
        const top = kept[kept.length - 1];
        if ((top === 'A' && ch === 'B') || (top === 'C' && ch === 'D')) {
            kept.pop();
        } else {
            kept.push(ch);
        }
    }
    return kept.length;
}
