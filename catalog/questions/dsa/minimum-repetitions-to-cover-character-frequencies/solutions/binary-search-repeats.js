function minRepeats(s, n) {
    const freq = new Array(26).fill(0);
    for (const ch of s) freq[ch.charCodeAt(0) - 97]++;
    const counts = freq.filter((c) => c > 0);
    let lo = 1, hi = Math.max(...counts);
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        let length = 0;
        for (const c of counts) length += Math.ceil(c / mid);
        if (length <= n) hi = mid; else lo = mid + 1;
    }
    return lo;
}
