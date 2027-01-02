/**
 * @param {string} s
 * @return {number}
 */
function minimumCost(s) {
    const n = s.length;
    let least = n * n; // more than any choice can cost
    for (let keep = 0; keep < n; keep++) {
        const paid = [];
        for (let i = 0; i + 1 < n; i++) {
            if (s[i] === s[i + 1]) paid.push(0);
            else if (i < keep) paid.push(i + 1); // flip 0..i
            else paid.push(n - i - 1);           // flip i+1..n-1
        }
        const cost = paid.reduce((sum, price) => sum + price, 0);
        least = Math.min(least, cost);
    }
    return least;
}
