function minTransportCost(weights, categories) {
    const zeros = [], ones = [];
    for (let i = 0; i < weights.length; i++) {
        (categories[i] === 0 ? zeros : ones).push(weights[i]);
    }
    if (zeros.length !== ones.length) return -1;
    const n = zeros.length;
    const perm = Array.from({ length: n }, (_, i) => i); // which item of ones each item of zeros takes
    const partners = new Array(n);
    const costs = new Array(n);
    let best = -1; // no pairing added up yet
    do {
        let total = 0;
        for (let i = 0; i < n; i++) {
            partners[i] = ones[perm[i]];
            costs[i] = Math.max(zeros[i], partners[i]);
            total += costs[i];
        }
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
