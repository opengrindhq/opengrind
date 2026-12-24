/**
 * @param {number[]} arr
 * @return {number}
 */
function oddEvenJumps(arr) {
    const n = arr.length;

    // Look at every later index and keep the best destination for this kind of jump. -1 means no jump.
    function nextIndex(i, odd) {
        let best = -1;
        for (let j = i + 1; j < n; j++) {
            if (odd) {
                if (arr[j] >= arr[i] && (best < 0 || arr[j] < arr[best])) best = j;
            } else if (arr[j] <= arr[i] && (best < 0 || arr[j] > arr[best])) {
                best = j;
            }
        }
        return best;
    }

    let good = 0;
    for (let start = 0; start < n; start++) {
        // A state is [index, whether the next jump is odd]. Its key in `seen` is one number.
        const seen = new Set([2 * start + 1]);
        const queue = [[start, true]];
        let reached = false;
        while (queue.length > 0) {
            const [i, odd] = queue.shift();
            if (i === n - 1) {
                reached = true;
                break;
            }
            const j = nextIndex(i, odd);
            const key = 2 * j + (odd ? 0 : 1);
            if (j >= 0 && !seen.has(key)) {
                seen.add(key);
                queue.push([j, !odd]);
            }
        }
        if (reached) good++;
    }
    return good;
}
