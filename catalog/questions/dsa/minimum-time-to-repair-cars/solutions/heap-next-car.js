/**
 * @param {number[]} ranks
 * @param {number} cars
 * @return {number}
 */
function repairCars(ranks, cars) {
    // Each entry is [minute this mechanic would finish one more car, rank, cars it has so far].
    const heap = [];
    const push = (entry) => {
        heap.push(entry);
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
                const left = 2 * i + 1, right = left + 1;
                let smallest = i;
                if (left < heap.length && heap[left][0] < heap[smallest][0]) smallest = left;
                if (right < heap.length && heap[right][0] < heap[smallest][0]) smallest = right;
                if (smallest === i) break;
                [heap[smallest], heap[i]] = [heap[i], heap[smallest]];
                i = smallest;
            }
        }
        return top;
    };
    for (const rank of ranks) push([rank, rank, 0]);
    let minutes = 0;
    for (let car = 1; car <= cars; car++) {
        let [finish, rank, done] = pop();  // the soonest finisher takes this car
        minutes = Math.max(minutes, finish);
        done++;
        const nextFinish = rank * (done + 1) * (done + 1);
        push([nextFinish, rank, done]);
    }
    return minutes;
}
