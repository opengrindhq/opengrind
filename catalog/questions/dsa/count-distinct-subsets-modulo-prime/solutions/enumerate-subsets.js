function countDistinctSubsets(arr) {
    const MOD = 1000000007;
    const n = arr.length;
    const choices = 2 ** n;
    let count = 0;
    for (let mask = 0; mask < choices; mask++) {
        // Each bit of mask says whether that position is in the choice.
        const chosen = [];
        for (let i = 0; i < n; i++) {
            if (Math.floor(mask / 2 ** i) % 2 === 1) chosen.push(i);
        }
        const values = chosen.map((i) => arr[i]);
        if (new Set(values).size === values.length) count++;
    }
    return count % MOD;
}
