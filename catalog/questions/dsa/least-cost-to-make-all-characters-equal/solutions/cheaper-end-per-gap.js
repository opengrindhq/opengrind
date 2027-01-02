/**
 * @param {string} s
 * @return {number}
 */
function minimumCost(s) {
    const n = s.length;
    let total = 0;
    for (let i = 0; i + 1 < n; i++) {
        const leftCost = i + 1;      // flip 0..i
        const rightFrom = i + 1;
        const rightCost = n - rightFrom; // flip rightFrom..n-1
        const paid = s[i] !== s[rightFrom] ? Math.min(leftCost, rightCost) : 0;
        total += paid;
    }
    return total;
}
