function minimumCost(nums, k, dist) {
    // Piece 1 always starts at 0. The other k - 1 starts lie in one window of dist + 1 positions,
    // so each window needs the sum of its k - 1 cheapest costs.
    const n = nums.length;
    const size = n - 1;
    const need = k - 1;
    // Positions 1 to n - 1 in cost order. Each gets a fixed place, 1 for the cheapest.
    const order = Array.from({ length: size }, (_, r) => r + 1);
    order.sort((x, y) => (nums[x] - nums[y]) || (x - y));
    const place = new Array(n).fill(0);
    order.forEach((i, r) => { place[i] = r + 1; });

    // A Fenwick tree over the places: for each block, how many of its positions are in the window, and their cost.
    const inside = new Array(size + 1).fill(0);
    const worth = new Array(size + 1).fill(0);
    const change = (i, sign) => {
        for (let j = place[i]; j <= size; j += j & -j) {
            inside[j] += sign;
            worth[j] += sign * nums[i];
        }
    };

    let top = 1; // the biggest power of two that is at most size
    while (top * 2 <= size) top *= 2;

    for (let i = 1; i <= dist; i++) change(i, 1);
    let best = Infinity;
    for (let left = 1; left < n - dist; left++) {
        const right = left + dist;
        if (left > 1) {
            const gone = left - 1;
            change(gone, -1);
        }
        change(right, 1);
        // Walk down the tree to add up the cheapest `need` costs in the window.
        let pos = 0, missing = need, cost = 0;
        for (let step = top; step > 0; step >>= 1) {
            const nxt = pos + step;
            if (nxt <= size && inside[nxt] <= missing) {
                pos = nxt;
                missing -= inside[nxt];
                cost += worth[nxt];
            }
        }
        if (cost < best) best = cost;
    }
    const total = nums[0] + best;
    return total;
}
