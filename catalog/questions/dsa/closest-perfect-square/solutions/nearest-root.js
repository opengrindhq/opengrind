function closestSquares(numbers) {
    const result = [];
    for (const n of numbers) {
        let low = Math.floor(Math.sqrt(n));
        while (low * low > n) low--;
        while ((low + 1) * (low + 1) <= n) low++;
        const high = low + 1;
        const down = n - low * low;
        const up = high * high - n;
        if (down <= up) {
            result.push([low * low, down]);
        } else {
            result.push([high * high, up]);
        }
    }
    return result;
}
