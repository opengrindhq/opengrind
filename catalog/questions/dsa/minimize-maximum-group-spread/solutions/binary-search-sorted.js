function minMaxSpread(photos, k) {
    const a = [...photos].sort((x, y) => x - y);
    const n = a.length;

    const starts = (limit) => {
        // ok[j] is 1 when a group can start at photo j: the photos before it split into groups within the limit.
        const ok = new Array(n + 1).fill(0);
        ok[0] = 1;
        // prefix[j] counts the 1s before place j.
        const prefix = new Array(n + 2).fill(0);
        prefix[1] = 1;
        let lo = 0; // the farthest back a group can start and stay within the limit
        for (let i = 1; i <= n; i++) {
            const newest = a[i - 1]; // the last photo of the group
            const last = i - k; // the latest start that leaves k photos in the group
            let good = 0;
            while (newest - a[lo] > limit) lo++;
            if (lo <= last) {
                const upto = prefix[last + 1];
                const before = prefix[lo];
                good = upto - before;
            }
            ok[i] = good > 0 ? 1 : 0;
            prefix[i + 1] = prefix[i] + ok[i];
        }
        return ok;
    };

    let low = 0;
    let high = a[n - 1] - a[0];
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        const ok = starts(mid);
        if (ok[n] === 1) high = mid;
        else low = mid + 1;
    }
    return low;
}
