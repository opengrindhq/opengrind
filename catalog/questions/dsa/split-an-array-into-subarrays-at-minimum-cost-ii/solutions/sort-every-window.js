function minimumCost(nums, k, dist) {
    const n = nums.length;
    const need = k - 1;
    let best = Infinity;
    for (let left = 1; left < n - dist; left++) {
        const right = left + dist;
        // Any `need` positions from left to right are allowed starts, so take the cheapest.
        const window = nums.slice(left, right + 1).sort((a, b) => a - b);
        let cost = 0;
        for (let r = 0; r < need; r++) cost += window[r];
        if (cost < best) best = cost;
    }
    const total = nums[0] + best;
    return total;
}
