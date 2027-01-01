function countValidPairs(arr, k, x) {
    let top = 0;
    for (const v of arr) top = Math.max(top, v);
    const pref = new Array(top + 1).fill(0);
    for (const v of arr) if (v % x === 0) pref[v]++;
    for (let value = 1; value <= top; value++) pref[value] += pref[value - 1];
    let total = 0;
    const n = arr.length;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const lo = arr[i], hi = arr[j];
            if (lo <= hi) {
                const upToHi = pref[hi];
                const belowLo = pref[lo - 1];
                const inside = upToHi - belowLo;
                if (inside === k) total++;
            }
        }
    }
    return total;
}
