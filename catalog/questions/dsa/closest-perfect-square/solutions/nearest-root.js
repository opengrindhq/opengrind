function closestSquares(numbers) {
    const result = [];
    for (const n of numbers) {
        let low = Math.floor(Math.sqrt(n));
        while (low * low > n) low--;
        while ((low + 1) * (low + 1) <= n) low++;
        const high = low + 1;
        const below = low * low;
        const above = high * high;
        const down = n - below;
        const up = above - n;
        if (down <= up) {
            result.push([below, down]);
        } else {
            result.push([above, up]);
        }
    }
    return result;
}
