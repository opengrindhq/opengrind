function takeCharacters(s, k) {
    const n = s.length;
    const prefix = [[0, 0, 0]];
    for (let i = 0; i < n; i++) {
        const next = prefix[i].slice();
        next[s.charCodeAt(i) - 97]++;
        prefix.push(next);
    }
    let best = n + 1;
    for (let left = 0; left <= n; left++) {
        // The fewest from the right that is enough with this many from the left. n + 1 means none is.
        let needRight = n + 1;
        for (let right = 0; right <= n - left; right++) {
            let enough = true;
            for (let c = 0; c < 3; c++) {
                const taken = prefix[left][c] + prefix[n][c] - prefix[n - right][c];
                if (taken < k) enough = false;
            }
            if (enough) needRight = Math.min(needRight, right);
        }
        const firstRight = n - needRight;
        const minutes = left + n - firstRight;
        best = Math.min(best, minutes);
    }
    return best > n ? -1 : best;
}
