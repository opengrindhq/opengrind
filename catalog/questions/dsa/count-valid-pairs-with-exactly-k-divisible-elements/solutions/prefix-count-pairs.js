function countValidPairs(arr, k, x) {
    let top = 0;
    for (const v of arr) top = Math.max(top, v);
    const pref = new Array(top + 1).fill(0);
    for (const v of arr) if (v % x === 0) pref[v]++;
    for (let v = 1; v <= top; v++) pref[v] += pref[v - 1];
    let total = 0;
    const n = arr.length;
    for (let i = 0; i < n; i++)
        for (let j = i + 1; j < n; j++)
            if (arr[i] <= arr[j] && pref[arr[j]] - pref[arr[i] - 1] === k) total++;
    return total;
}
