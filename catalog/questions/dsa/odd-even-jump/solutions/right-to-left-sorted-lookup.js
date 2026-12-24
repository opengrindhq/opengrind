/**
 * @param {number[]} arr
 * @return {number}
 */
function oddEvenJumps(arr) {
    const n = arr.length;
    // Walk from right to left. `values` holds the distinct values to the right of the current index, sorted.
    // `first` maps each one to the smallest index that holds it.
    const values = [];
    const first = new Map();
    const nextOdd = new Array(n).fill(-1);  // -1 means no jump
    const nextEven = new Array(n).fill(-1);
    for (let i = n - 1; i >= 0; i--) {
        const v = arr[i];
        let up = 0, hi = values.length;  // ends with `up` at the smallest value >= v
        while (up < hi) {
            const mid = (up + hi) >> 1;
            if (values[mid] < v) up = mid + 1; else hi = mid;
        }
        const oddTo = up < values.length ? first.get(values[up]) : -1;
        const down = values[up] === v ? up : up - 1;  // largest value <= v
        const evenTo = down >= 0 ? first.get(values[down]) : -1;
        nextOdd[i] = oddTo;
        nextEven[i] = evenTo;
        if (!first.has(v)) values.splice(up, 0, v);
        first.set(v, i);  // i is smaller than every index stored so far
    }
    // canOdd[i]: a walk about to make an odd jump from i reaches the end. canEven works the same way.
    const canOdd = new Array(n).fill(false);
    const canEven = new Array(n).fill(false);
    canOdd[n - 1] = canEven[n - 1] = true;
    for (let start = n - 2; start >= 0; start--) {
        const afterOdd = nextOdd[start], afterEven = nextEven[start];
        canOdd[start] = afterOdd >= 0 && canEven[afterOdd];
        canEven[start] = afterEven >= 0 && canOdd[afterEven];
    }
    const good = canOdd.filter(Boolean).length;  // the first jump is always an odd one
    return good;
}
