function minSumAfterHalving(nums, k) {
    const values = [...nums];
    for (let op = 0; op < k; op++) {
        let i = 0; // the largest element now, the first one on a tie
        for (let j = 1; j < values.length; j++) {
            if (values[j] > values[i]) i = j;
        }
        const largest = values[i];
        const half = Math.floor(largest / 2);
        const saved = largest - half; // what this halving takes off the sum
        if (saved === 0) break; // every element is 0
        values[i] = half;
    }
    return values.reduce((sum, x) => sum + x, 0);
}
