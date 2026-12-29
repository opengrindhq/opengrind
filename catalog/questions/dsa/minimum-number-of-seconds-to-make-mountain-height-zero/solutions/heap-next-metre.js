/**
 * @param {number} mountainHeight
 * @param {number[]} workerTimes
 * @return {number}
 */
function minNumberOfSeconds(mountainHeight, workerTimes) {
    // Each entry is [second this worker would finish one more metre, worker, metres it has so far].
    const heap = [];
    const before = (a, b) => a[0] !== b[0] ? a[0] < b[0] : a[1] < b[1];
    const push = (entry) => {
        heap.push(entry);
        let i = heap.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (!before(heap[i], heap[parent])) break;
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
                const left = 2 * i + 1, right = left + 1;
                let smallest = i;
                if (left < heap.length && before(heap[left], heap[smallest])) smallest = left;
                if (right < heap.length && before(heap[right], heap[smallest])) smallest = right;
                if (smallest === i) break;
                [heap[smallest], heap[i]] = [heap[i], heap[smallest]];
                i = smallest;
            }
        }
        return top;
    };
    for (let worker = 0; worker < workerTimes.length; worker++) push([workerTimes[worker], worker, 0]);
    let seconds = 0;
    for (let metre = 1; metre <= mountainHeight; metre++) {
        let [finish, worker, done] = pop();  // the soonest finisher takes this metre
        seconds = finish;  // offers only grow, so the latest one taken is the largest
        done++;
        const extra = workerTimes[worker] * (done + 1);  // each metre is slower than the one before
        const nextFinish = finish + extra;
        push([nextFinish, worker, done]);
    }
    return seconds;
}
