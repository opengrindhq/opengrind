function snipingDetection(user_ids, timestamps, k, w) {
    const windows = new Map(); // user -> the times of their recent bids, and where the kept ones start
    const heap = []; // users who may qualify, smallest ID in front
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
        const cutoff = t - w; // a bid at or before this time no longer counts
        if (!windows.has(uid)) windows.set(uid, { q: [], h: 0 });
        const mine = windows.get(uid);
        mine.q.push(t);
        while (mine.h < mine.q.length && mine.q[mine.h] <= cutoff) mine.h++;
        const qualifies = mine.q.length - mine.h >= k ? 1 : 0;
        if (qualifies) push(uid);
        let smallest = -1;
        while (heap.length > 0) {
            const front = heap[0];
            const times = windows.get(front);
            while (times.h < times.q.length && times.q[times.h] <= cutoff) times.h++;
            const live = times.q.length - times.h;
            if (live >= k) {
                smallest = front;
                break;
            }
            pop();
        }
        out.push([qualifies, smallest]);
    }
    return out;
}
