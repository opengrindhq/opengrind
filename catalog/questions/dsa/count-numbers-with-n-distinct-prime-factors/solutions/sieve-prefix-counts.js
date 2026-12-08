function countWithPrimeFactors(lows, highs, counts) {
    const limit = 10000;
    const distinct = new Array(limit + 1).fill(0);
    for (let p = 2; p <= limit; p++) {
        if (distinct[p] === 0) {
            for (let m = p; m <= limit; m += p) distinct[m]++;
        }
    }
    const prefix = [];
    for (let k = 0; k <= 10; k++) prefix.push(new Array(limit + 1).fill(0));
    for (let x = 1; x <= limit; x++) {
        for (let k = 0; k <= 10; k++) prefix[k][x] = prefix[k][x - 1];
        prefix[distinct[x]][x]++;
    }
    const answer = [];
    for (let i = 0; i < lows.length; i++) {
        const n = counts[i];
        answer.push(prefix[n][highs[i]] - prefix[n][lows[i] - 1]);
    }
    return answer;
}
