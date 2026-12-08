function minInsertions(s) {
    const n = s.length;
    // cost[i][j]: the fewest insertions that make s[i..j] a palindrome.
    const cost = Array.from({ length: n }, () => new Array(n).fill(0));
    for (let i = n - 2; i >= 0; i--) {
        for (let j = i + 1; j < n; j++) {
            if (s[i] === s[j]) cost[i][j] = cost[i + 1][j - 1];
            else cost[i][j] = 1 + Math.min(cost[i + 1][j], cost[i][j - 1]);
        }
    }
    return cost[0][n - 1];
}
