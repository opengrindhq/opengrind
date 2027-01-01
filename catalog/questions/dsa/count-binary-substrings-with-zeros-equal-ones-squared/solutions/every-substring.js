function countZeroSquareSubstrings(s) {
    const n = s.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        let ones = 0;
        for (let end = start; end < n; end++) {
            if (s[end] === '1') ones++;
            const zeros = (end - start + 1) - ones;
            const needed = ones * ones;
            if (zeros === needed) total++;
        }
    }
    return total;
}
