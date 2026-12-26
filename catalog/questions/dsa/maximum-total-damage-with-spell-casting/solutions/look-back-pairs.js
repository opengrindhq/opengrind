function maximumTotalDamage(power) {
    const groupTotal = new Map();
    for (const p of power) groupTotal.set(p, (groupTotal.get(p) || 0) + p);
    const values = [...groupTotal.keys()].sort((a, b) => a - b);
    const best = new Array(values.length).fill(0); // best[i]: best total using only the damages up to values[i]
    for (let i = 0; i < values.length; i++) {
        const v = values[i];
        const limit = v - 3; // an earlier damage up to here fits with v
        let earlier = 0;
        for (let j = 0; j < i; j++) {
            if (values[j] <= limit) earlier = Math.max(earlier, best[j]);
        }
        const group = groupTotal.get(v);
        const cast = earlier + group;
        const skip = i > 0 ? best[i - 1] : 0;
        best[i] = Math.max(skip, cast);
    }
    return best[best.length - 1];
}
