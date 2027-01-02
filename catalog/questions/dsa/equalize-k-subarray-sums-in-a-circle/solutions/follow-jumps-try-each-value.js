function makeSubKSumEqual(arr, k) {
    const n = arr.length;
    const placed = new Array(n).fill(false);
    let total = 0;
    for (let start = 0; start < n; start++) {
        if (placed[start]) {
            continue;
        }
        // Jump k places at a time from start. Every position reached must end up holding one value.
        const positions = [];
        let i = start;
        while (!placed[i]) {
            placed[i] = true;
            positions.push(i);
            i = (i + k) % n;
        }
        const values = positions.map((p) => arr[p]);
        // Some value already in the group is a cheapest target, so price each one.
        let best = -1;
        for (const target of values) {
            let cost = 0;
            for (const v of values) {
                const gap = Math.abs(v - target);
                cost += gap;
            }
            if (best === -1 || cost < best) {
                best = cost;
            }
        }
        total += best;
    }
    return total;
}
