function minimumCost(nums, k, dist) {
    const m = nums.length - 1;
    const values = nums.slice(1);
    const order = Array.from({ length: m }, (_, j) => j);
    order.sort((x, y) => (values[x] - values[y]) || (x - y));
    const rank = new Array(m);
    order.forEach((j, r) => { rank[j] = r + 1; });
    const count = new Array(m + 1).fill(0);
    const total = new Array(m + 1).fill(0);
    const update = (j, sign) => {
        for (let i = rank[j]; i <= m; i += i & -i) {
            count[i] += sign;
            total[i] += sign * values[j];
        }
    };
    const need = k - 1;
    let highest = 1;
    while (highest * 2 <= m) highest *= 2;
    let best = Infinity;
    for (let a = 0; a < m - dist; a++) {
        if (a === 0) {
            for (let j = 0; j <= dist; j++) update(j, 1);
        } else {
            update(a - 1, -1);
            update(a + dist, 1);
        }
        let pos = 0, got = 0, acc = 0;
        for (let step = highest; step > 0; step >>= 1) {
            const nxt = pos + step;
            if (nxt <= m && got + count[nxt] <= need) {
                pos = nxt;
                got += count[nxt];
                acc += total[nxt];
            }
        }
        if (acc < best) best = acc;
    }
    return nums[0] + best;
}
