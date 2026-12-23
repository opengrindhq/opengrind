/**
 * @param {number} n
 * @return {number}
 */
function integerBreak(n) {
    // The most a rest of m can give, kept whole or cut again.
    function best(m) {
        let most = m;
        for (let first = 1; first < m; first++) {
            const rest = m - first;
            most = Math.max(most, first * best(rest));
        }
        return most;
    }

    let answer = 0;
    // n itself can't stay whole, so its first piece is always smaller than n.
    for (let first = 1; first < n; first++) {
        const rest = n - first;
        const restMost = best(rest);
        const product = first * restMost;
        answer = Math.max(answer, product);
    }
    return answer;
}
