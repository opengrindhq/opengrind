/**
 * @param {string} s
 * @return {number}
 */
function countPrimeSplits(s) {
    const n = s.length;
    const ways = new Array(n + 1).fill(0);
    ways[0] = 1;
    for (let end = 1; end <= n; end++) {
        for (let start = 0; start < end; start++) {
            if (s[start] === '0') continue;
            if (isPrime(parseInt(s.substring(start, end), 10))) {
                ways[end] += ways[start];
            }
        }
    }
    return ways[n];
}

function isPrime(x) {
    if (x < 2) return false;
    if (x % 2 === 0) return x === 2;
    for (let d = 3; d * d <= x; d += 2) {
        if (x % d === 0) return false;
    }
    return true;
}
