/**
 * @param {number[]} arr
 * @param {number[]} brr
 * @param {number} k
 * @return {number}
 */
function minCost(arr, brr, k) {
    const n = arr.length;
    const perm = Array.from({ length: n }, (_, i) => i); // which position of arr each place takes its value from
    let best = -1; // no order added up yet
    do {
        const order = perm.map((p) => arr[p]);
        let gapTotal = 0;
        for (let i = 0; i < n; i++) gapTotal += Math.abs(order[i] - brr[i]);
        // Leaving arr as it is needs no payment. Any other order takes one rearrangement.
        const payment = order.every((value, i) => value === arr[i]) ? 0 : k;
        const total = payment + gapTotal;
        if (best < 0 || total < best) best = total;
    } while (nextPerm(perm));
    return best;
}

// Changes perm to the next arrangement in dictionary order. False when there is none.
function nextPerm(perm) {
    let left = perm.length - 2;
    while (left >= 0 && perm[left] > perm[left + 1]) left--;
    if (left < 0) return false;
    let right = perm.length - 1;
    while (perm[right] < perm[left]) right--;
    [perm[left], perm[right]] = [perm[right], perm[left]];
    for (let lo = left + 1, hi = perm.length - 1; lo < hi; lo++, hi--) {
        [perm[lo], perm[hi]] = [perm[hi], perm[lo]];
    }
    return true;
}
