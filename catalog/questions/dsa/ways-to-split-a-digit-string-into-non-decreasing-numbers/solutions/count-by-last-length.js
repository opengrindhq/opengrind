/**
 * @param {string} num
 * @return {number}
 */
function numberOfCombinations(num) {
    const MOD = 1000000007;
    const n = num.length;
    // upto[end][length]: the splits of num[0..end) whose last number has at most length digits.
    const upto = new Array(n + 1);
    upto[0] = [0];
    for (let end = 1; end <= n; end++) {
        const row = new Array(end + 1).fill(0);
        let total = 0;
        for (let length = 1; length <= end; length++) {
            const start = end - length;
            let ways = 0;
            if (num[start] !== '0') {
                const last = num.slice(start, end);
                if (start === 0) {
                    ways = 1;
                } else {
                    const prev = upto[start];
                    if (length > start) {
                        // Every number before this one is shorter, so every split of that text counts.
                        ways = prev[start];
                    } else {
                        // Shorter numbers before it always count. The one of the same length counts if it is not larger.
                        const shorter = prev[length - 1];
                        const same = ((prev[length] - shorter) % MOD + MOD) % MOD;
                        ways = shorter;
                        if (same !== 0) {
                            const before = num.slice(start - length, start);
                            if (before <= last) {
                                ways += same;
                            }
                        }
                    }
                }
            }
            total = (total + ways) % MOD;
            row[length] = total;
        }
        upto[end] = row;
    }
    return upto[n][n];
}
