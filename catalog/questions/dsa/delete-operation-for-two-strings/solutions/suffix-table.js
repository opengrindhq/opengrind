function minDistance(word1, word2) {
    const n = word1.length, m = word2.length;
    // steps[i][j]: deletions needed to make word1 from i and word2 from j equal.
    const steps = Array.from({ length: n + 1 }, () => new Array(m + 1).fill(0));
    for (let i = n; i >= 0; i--) {
        for (let j = m; j >= 0; j--) {
            if (i === n) steps[i][j] = m - j;
            else if (j === m) steps[i][j] = n - i;
            else if (word1[i] === word2[j]) steps[i][j] = steps[i + 1][j + 1];
            else steps[i][j] = 1 + Math.min(steps[i + 1][j], steps[i][j + 1]);
        }
    }
    return steps[0][0];
}
