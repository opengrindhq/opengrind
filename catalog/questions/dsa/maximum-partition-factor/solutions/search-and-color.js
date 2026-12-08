function maxPartitionFactor(xs, ys) {
    const n = xs.length;
    if (n === 2) return 0;
    const splittable = (d) => {
        const color = new Array(n).fill(-1);
        for (let start = 0; start < n; start++) {
            if (color[start] !== -1) continue;
            color[start] = 0;
            const stack = [start];
            while (stack.length > 0) {
                const u = stack.pop();
                for (let v = 0; v < n; v++) {
                    if (v === u || Math.abs(xs[u] - xs[v]) + Math.abs(ys[u] - ys[v]) >= d) continue;
                    if (color[v] === -1) {
                        color[v] = 1 - color[u];
                        stack.push(v);
                    } else if (color[v] === color[u]) {
                        return false;
                    }
                }
            }
        }
        return true;
    };
    let lo = 0, hi = 40001;
    while (hi - lo > 1) {
        const mid = Math.floor((lo + hi) / 2);
        if (splittable(mid)) lo = mid;
        else hi = mid;
    }
    return lo;
}
