function mergeInPlace(first, second) {
    const n = first.length, m = second.length;
    let gap = Math.floor((n + m + 1) / 2);
    while (gap > 0) {
        for (let i = 0; i + gap < n + m; i++) {
            const j = i + gap;
            // Positions n and up live in second, at position - n.
            const a = i < n ? first[i] : second[i - n];
            const b = j < n ? first[j] : second[j - n];
            if (a > b) {
                if (i < n) first[i] = b; else second[i - n] = b;
                if (j < n) first[j] = a; else second[j - n] = a;
            }
        }
        gap = gap === 1 ? 0 : Math.floor((gap + 1) / 2);
    }
}
