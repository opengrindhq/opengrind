/**
 * @param {string} num
 * @return {number}
 */
function numberOfCombinations(num) {
    const MOD = 1000000007;
    const n = num.length;
    // upto[end][len]: the splits of num[0..end) whose last number has at most len digits.
    const upto = new Array(n + 1);
    upto[0] = [0];
    for (let end = 1; end <= n; end++) {
        const row = new Array(end + 1).fill(0);
        let total = 0;
        for (let len = 1; len <= end; len++) {
            const start = end - len;
            let ways = 0;
            if (num[start] !== '0') {
                if (start === 0) {
                    ways = 1;
                } else if (len > start) {
                    ways = upto[start][start];
                } else {
                    const prev = upto[start];
                    ways = prev[len - 1];
                    const same = ((prev[len] - ways) % MOD + MOD) % MOD;
                    if (same !== 0 && num.slice(start - len, start) <= num.slice(start, end)) {
                        ways += same;
                    }
                }
            }
            total = (total + ways) % MOD;
            row[len] = total;
        }
        upto[end] = row;
    }
    return upto[n][n];
}
