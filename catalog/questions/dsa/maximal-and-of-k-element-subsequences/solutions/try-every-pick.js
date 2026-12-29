function maxAndCount(nums, k) {
    const MOD = 1000000007;
    const n = nums.length;
    let best = -1; // below any AND, so the first pick always takes over
    let count = 0;
    const pick = []; // k positions, in rising order
    for (let i = 0; i < k; i++) pick.push(i);
    while (true) {
        let value = nums[pick[0]];
        for (const p of pick) value &= nums[p];
        if (value > best) {
            best = value;
            count = 1;
        } else if (value === best) {
            count++;
        }
        // The next pick: move the last position that still has room, and pack the rest after it.
        let i = k - 1;
        while (i >= 0 && pick[i] === n - k + i) i--;
        if (i < 0) break;
        pick[i]++;
        for (let j = i + 1; j < k; j++) pick[j] = pick[j - 1] + 1;
    }
    return [best, count % MOD];
}
