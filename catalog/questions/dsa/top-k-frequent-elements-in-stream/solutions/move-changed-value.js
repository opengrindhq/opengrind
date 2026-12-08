function topKStream(nums, k) {
    const counts = new Map();
    const top = [];
    const out = [];
    for (const x of nums) {
        const c = (counts.get(x) || 0) + 1;
        counts.set(x, c);
        const old = top.indexOf(x);
        if (old >= 0) top.splice(old, 1);
        let pos = 0;
        while (pos < top.length) {
            const t = top[pos];
            const ct = counts.get(t);
            if (ct > c || (ct === c && t < x)) pos++;
            else break;
        }
        top.splice(pos, 0, x);
        if (top.length > k) top.length = k;
        out.push(top.slice());
    }
    return out;
}
