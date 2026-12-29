function minCostWindows(heights, k) {
    let size = 0;
    for (const height of heights) {
        size = Math.max(size, height);
    }
    const count = new Array(size + 1).fill(0);  // Fenwick tree: how many of the window's piles each block holds
    const total = new Array(size + 1).fill(0);  // Fenwick tree: how many dominoes those piles have
    let windowSum = 0;
    const rank = Math.floor((k + 1) / 2);
    let topStep = 1;
    while (topStep * 2 <= size) topStep *= 2;
    const result = [];
    for (let i = 0; i < heights.length; i++) {
        const entering = heights[i];
        for (let j = entering; j <= size; j += j & -j) {
            count[j]++;
            total[j] += entering;
        }
        windowSum += entering;
        const start = i - k + 1;
        if (start > 0) {
            const leaving = heights[start - 1];
            for (let j = leaving; j <= size; j += j & -j) {
                count[j]--;
                total[j] -= leaving;
            }
            windowSum -= leaving;
        }
        if (start >= 0) {
            // Skip every block that ends before the middle pile.
            let need = rank;
            let pos = 0;
            for (let step = topStep; step > 0; step >>= 1) {
                const nxt = pos + step;
                if (nxt <= size && count[nxt] < need) {
                    pos = nxt;
                    need -= count[nxt];
                }
            }
            const level = pos + 1;
            // Price the piles at or below the level, then the piles above it.
            let lowCount = 0;
            let lowSum = 0;
            for (let j = level; j > 0; j -= j & -j) {
                lowCount += count[j];
                lowSum += total[j];
            }
            const highCount = k - lowCount;
            const highSum = windowSum - lowSum;
            const raiseCost = level * lowCount - lowSum;
            const lowerCost = highSum - level * highCount;
            const cost = raiseCost + lowerCost;
            result.push(cost);
        }
    }
    return result;
}
