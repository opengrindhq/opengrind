/**
 * @param {string} s
 * @param {number} k
 * @return {boolean}
 */
function maxSubstringLength(s, k) {
    if (k === 0) return true;
    const n = s.length;
    const first = new Array(26).fill(-1);
    const last = new Array(26).fill(-1);
    for (let i = 0; i < n; i++) {
        const c = s.charCodeAt(i) - 97;
        if (first[c] < 0) first[c] = i;
        last[c] = i;
    }
    const pieces = [];
    for (let start = 0; start < n; start++) {
        if (first[s.charCodeAt(start) - 97] !== start) continue;
        let end = last[s.charCodeAt(start) - 97];
        let valid = true;
        for (let pos = start; pos <= end; pos++) {
            const letter = s.charCodeAt(pos) - 97;
            if (first[letter] < start) {
                valid = false;
                break;
            }
            end = Math.max(end, last[letter]);
        }
        if (valid && !(start === 0 && end === n - 1)) pieces.push([end, start]);
    }
    pieces.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    let count = 0;
    let lastEnd = -1;
    for (const [end, start] of pieces) {
        if (start > lastEnd) {
            count++;
            lastEnd = end;
        }
    }
    return count >= k;
}
