function trailingZeros(m) {
    let count = 0;
    let power = 5;
    while (power <= m) {
        count += Math.floor(m / power);  // the numbers up to m that hold one more 5
        power *= 5;
    }
    return count;
}

function smallestFactorial(n) {
    let lo = 1, hi = 5 * n + 5;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        const zeros = trailingZeros(mid);
        if (zeros >= n) {
            hi = mid;  // enough: mid may be the answer, anything larger is not
        } else {
            lo = mid + 1;  // too few: mid and everything smaller are out
        }
    }
    return lo;
}
