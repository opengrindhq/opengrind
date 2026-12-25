/**
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function kInversePairs(n, k) {
    const MOD = 1000000007;
    let count = 0;
    const arrangement = Array.from({ length: n }, (_, i) => i + 1);
    do {
        let pairs = 0;
        for (let i = 0; i < n; i++) {
            for (let j = i + 1; j < n; j++) {
                if (arrangement[i] > arrangement[j]) pairs++;
            }
        }
        if (pairs === k) count++;
    } while (nextArrangement(arrangement));
    return count % MOD;
}

// Moves to the next arrangement in dictionary order. Returns false after the last one.
function nextArrangement(a) {
    let i = a.length - 2;
    while (i >= 0 && a[i] > a[i + 1]) i--;
    if (i < 0) return false;
    let j = a.length - 1;
    while (a[j] < a[i]) j--;
    [a[i], a[j]] = [a[j], a[i]];
    for (let left = i + 1, right = a.length - 1; left < right; left++, right--) {
        [a[left], a[right]] = [a[right], a[left]];
    }
    return true;
}
