/**
 * @param {string} s
 * @return {number}
 */
function countPrimeSplits(s) {
    const n = s.length;
    // The ways to cut the digits from position i to the end.
    function countFrom(i) {
        if (i === n) {
            return 1;  // nothing is left: the cut is finished, which is one way
        }
        if (s[i] === '0') {
            return 0;  // no piece starts with 0
        }
        let total = 0;
        for (let end = i + 1; end <= n; end++) {
            const piece = s.substring(i, end);  // a first piece to try
            if (isPrime(parseInt(piece, 10))) {
                const found = countFrom(end);  // the ways to cut what is left
                const before = total;  // the ways that start with a shorter piece
                total = before + found;
            }
        }
        return total;
    }
    return countFrom(0);
}

function isPrime(x) {
    if (x < 2) return false;
    if (x % 2 === 0) return x === 2;
    for (let d = 3; d * d <= x; d += 2) {
        if (x % d === 0) return false;
    }
    return true;
}
