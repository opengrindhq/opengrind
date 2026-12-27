function topKStream(nums, k) {
    const counts = new Map();
    const top = [];
    const out = [];
    for (const x of nums) {
        const count = (counts.get(x) || 0) + 1;
        counts.set(x, count);
        // Only x changed. Lift it out: the numbers left are still in the right order.
        const old = top.indexOf(x);
        if (old >= 0) top.splice(old, 1);
        let pos = 0;
        while (pos < top.length) {
            const other = top[pos];
            const otherCount = counts.get(other);
            if (otherCount > count || (otherCount === count && other < x)) pos++; // other still ranks ahead of x
            else break;
        }
        top.splice(pos, 0, x);
        if (top.length > k) top.length = k;
        out.push(top.slice());
    }
    return out;
}
