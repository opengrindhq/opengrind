function minTimeToReach(moveTime) {
    const rows = moveTime.length, cols = moveTime[0].length;
    const earliest = moveTime.map(row => row.map(() => Infinity));
    earliest[0][0] = 0;

    // A small binary min-heap of [time, row, col] entries, ordered by time.
    const heap = [];
    const push = (entry) => {
        heap.push(entry);
        let k = heap.length - 1;
        while (k > 0) {
            const parent = (k - 1) >> 1;
            if (heap[parent][0] <= heap[k][0]) break;
            [heap[parent], heap[k]] = [heap[k], heap[parent]];
            k = parent;
        }
    };
    const pop = () => {
        const top = heap[0];
        const last = heap.pop();
        if (heap.length > 0) {
            heap[0] = last;
            let k = 0;
            for (;;) {
                const left = 2 * k + 1, right = left + 1;
                let smallest = k;
                if (left < heap.length && heap[left][0] < heap[smallest][0]) smallest = left;
                if (right < heap.length && heap[right][0] < heap[smallest][0]) smallest = right;
                if (smallest === k) break;
                [heap[smallest], heap[k]] = [heap[k], heap[smallest]];
                k = smallest;
            }
        }
        return top;
    };

    push([0, 0, 0]);
    const dr = [1, -1, 0, 0], dc = [0, 0, 1, -1];
    while (heap.length > 0) {
        const [now, i, j] = pop();
        if (i === rows - 1 && j === cols - 1) return now;
        if (now > earliest[i][j]) continue;
        for (let d = 0; d < 4; d++) {
            const x = i + dr[d], y = j + dc[d];
            if (x < 0 || x >= rows || y < 0 || y >= cols) continue;
            const opens = moveTime[x][y];
            const start = Math.max(now, opens); // wait until the room opens
            const arrive = start + 1;           // then spend one second stepping in
            if (arrive < earliest[x][y]) {
                earliest[x][y] = arrive;
                push([arrive, x, y]);
            }
        }
    }
    return -1;
}
