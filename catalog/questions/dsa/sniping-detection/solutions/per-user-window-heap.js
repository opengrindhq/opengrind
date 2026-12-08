function snipingDetection(user_ids, timestamps, k, w) {
    const windows = new Map();
    const heap = [];
    const push = (v) => {
        heap.push(v);
        let i = heap.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (heap[p] <= heap[i]) break;
            [heap[p], heap[i]] = [heap[i], heap[p]];
            i = p;
        }
    };
    const pop = () => {
        const last = heap.pop();
        if (heap.length === 0) return;
        heap[0] = last;
        let i = 0;
        for (;;) {
            const l = 2 * i + 1;
            const r = l + 1;
            let m = i;
            if (l < heap.length && heap[l] < heap[m]) m = l;
            if (r < heap.length && heap[r] < heap[m]) m = r;
            if (m === i) break;
            [heap[m], heap[i]] = [heap[i], heap[m]];
            i = m;
        }
    };
    const out = [];
    for (let i = 0; i < user_ids.length; i++) {
        const uid = user_ids[i];
        const t = timestamps[i];
        if (!windows.has(uid)) windows.set(uid, { q: [], h: 0 });
        const dq = windows.get(uid);
        dq.q.push(t);
        while (dq.h < dq.q.length && dq.q[dq.h] <= t - w) dq.h++;
        if (dq.q.length - dq.h >= k) push(uid);
        let answer = -1;
        while (heap.length > 0) {
            const top = heap[0];
            const d = windows.get(top);
            while (d.h < d.q.length && d.q[d.h] <= t - w) d.h++;
            if (d.q.length - d.h >= k) {
                answer = top;
                break;
            }
            pop();
        }
        out.push([dq.q.length - dq.h >= k ? 1 : 0, answer]);
    }
    return out;
}
