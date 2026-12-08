function minCostWindows(heights, k) {
    const size = 100000;
    const count = new Array(size + 1).fill(0);
    const total = new Array(size + 1).fill(0);
    const result = [];
    let windowSum = 0;
    const targetRank = Math.floor((k + 1) / 2);
    for (let i = 0; i < heights.length; i++) {
        const h = heights[i];
        for (let j = h; j <= size; j += j & -j) {
            count[j]++;
            total[j] += h;
        }
        windowSum += h;
        if (i >= k) {
            const old = heights[i - k];
            for (let j = old; j <= size; j += j & -j) {
                count[j]--;
                total[j] -= old;
            }
            windowSum -= old;
        }
        if (i >= k - 1) {
            let rank = targetRank;
            let pos = 0;
            for (let step = 1 << 16; step > 0; step >>= 1) {
                const nxt = pos + step;
                if (nxt <= size && count[nxt] < rank) {
                    pos = nxt;
                    rank -= count[nxt];
                }
            }
            const m = pos + 1;
            let c = 0, s = 0;
            for (let j = m; j > 0; j -= j & -j) {
                c += count[j];
                s += total[j];
            }
            result.push(m * c - s + (windowSum - s) - m * (k - c));
        }
    }
    return result;
}
