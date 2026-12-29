function minRepeats(s, n) {
    const freq = new Array(26).fill(0);
    for (const ch of s) freq[ch.charCodeAt(0) - 97]++;
    const counts = freq.filter((c) => c > 0);
    let x = 1;
    while (true) {
        // With x equal copies, one copy needs each letter's count divided by x, rounded up.
        let length = 0;
        for (const c of counts) {
            const share = Math.ceil(c / x);
            length += share;
        }
        if (length <= n) return x;
        x++;
    }
}
