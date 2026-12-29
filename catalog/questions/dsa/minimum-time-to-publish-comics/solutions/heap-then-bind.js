function minTimeToPublishComics(comics, printing, binders, minutes) {
    // One entry for each printer: [the minute its next comic would be printed, its minutes for one comic].
    const heap = [];
    const push = (item) => {
        heap.push(item);
        let i = heap.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (heap[parent][0] <= heap[i][0]) break;
            [heap[parent], heap[i]] = [heap[i], heap[parent]];
            i = parent;
        }
    };
    const pop = () => {
        const top = heap[0];
        const last = heap.pop();
        if (heap.length > 0) {
            heap[0] = last;
            let i = 0;
            while (true) {
                const l = 2 * i + 1, r = l + 1;
                let m = i;
                if (l < heap.length && heap[l][0] < heap[m][0]) m = l;
                if (r < heap.length && heap[r][0] < heap[m][0]) m = r;
                if (m === i) break;
                [heap[m], heap[i]] = [heap[i], heap[m]];
                i = m;
            }
        }
        return top;
    };
    for (const t of printing) push([t, t]);
    const finish = new Array(comics); // finish[j] is the minute comic j is bound
    for (let j = 0; j < comics; j++) {
        const [ready, t] = pop();
        const nextReady = ready + t;
        push([nextReady, t]);
        // Binders free up in order, so comic j gets the binder that comic j - binders used.
        const freeAt = j >= binders ? finish[j - binders] : 0;
        const start = Math.max(ready, freeAt);
        const done = start + minutes;
        finish[j] = done;
    }
    return finish[comics - 1];
}
