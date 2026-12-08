/**
 * @param {number[]} arr
 * @return {number}
 */
function oddEvenJumps(arr) {
    const n = arr.length;
    // Walk from right to left. `values` stays sorted; `first` maps each value to the smallest index holding it.
    const values = [];
    const first = new Map();
    const nextOdd = new Array(n).fill(-1);
    const nextEven = new Array(n).fill(-1);
    for (let i = n - 1; i >= 0; i--) {
        const v = arr[i];
        let lo = 0, hi = values.length;  // first position whose value is >= v
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (values[mid] < v) lo = mid + 1; else hi = mid;
        }
        if (lo < values.length) nextOdd[i] = first.get(values[lo]);
        const up = lo < values.length && values[lo] === v ? lo + 1 : lo;  // positions below `up` are <= v
        if (up > 0) nextEven[i] = first.get(values[up - 1]);
        if (!first.has(v)) values.splice(lo, 0, v);
        first.set(v, i);  // i is smaller than every index stored so far
    }
    const canOdd = new Array(n).fill(false);
    const canEven = new Array(n).fill(false);
    canOdd[n - 1] = canEven[n - 1] = true;
    for (let i = n - 2; i >= 0; i--) {
        if (nextOdd[i] >= 0) canOdd[i] = canEven[nextOdd[i]];
        if (nextEven[i] >= 0) canEven[i] = canOdd[nextEven[i]];
    }
    return canOdd.filter(Boolean).length;
}
