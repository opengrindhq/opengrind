function numWays(words, target) {
    const MOD = 1000000007;
    const width = words[0].length;
    const m = target.length;
    // ways[i]: how many ways there are to spell target[:i] using the columns seen so far.
    const ways = new Array(m + 1).fill(0);
    ways[0] = 1;
    for (let k = 0; k < width; k++) {
        // How many words hold each letter in this column.
        const letterCount = new Array(26).fill(0);
        for (const word of words) letterCount[word.charCodeAt(k) - 97]++;
        for (let i = m; i >= 1; i--) {
            ways[i] = (ways[i] + ways[i - 1] * letterCount[target.charCodeAt(i - 1) - 97]) % MOD;
        }
    }
    return ways[m];
}
