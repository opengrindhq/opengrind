/**
 * @param {number[]} a
 * @param {number[]} b
 * @return {number}
 */
function minProductSum(a, b) {
    const n = a.length;
    const picks = Array.from({ length: n }, (_, i) => i); // which value of a each position takes
    let best = -1; // no order added up yet
    do {
        let total = 0;
        for (let i = 0; i < n; i++) {
            total += a[picks[i]] * b[i];
        }
        if (best < 0 || total < best) best = total;
    } while (nextOrder(picks));
    return best;
}

// Changes picks to the next order in dictionary order. False when there is none.
function nextOrder(picks) {
    let left = picks.length - 2;
    while (left >= 0 && picks[left] > picks[left + 1]) left--;
    if (left < 0) return false;
    let right = picks.length - 1;
    while (picks[right] < picks[left]) right--;
    [picks[left], picks[right]] = [picks[right], picks[left]];
    for (let lo = left + 1, hi = picks.length - 1; lo < hi; lo++, hi--) {
        [picks[lo], picks[hi]] = [picks[hi], picks[lo]];
    }
    return true;
}
