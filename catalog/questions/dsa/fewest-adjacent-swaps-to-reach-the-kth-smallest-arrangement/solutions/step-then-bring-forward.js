/**
 * @param {string} num
 * @param {number} k
 * @return {number}
 */
function getMinSwaps(num, k) {
    const target = num.split('');
    for (let step = 1; step <= k; step++) {
        nextArrangement(target);
    }
    const cur = num.split('');
    let swaps = 0;
    for (let place = 0; place < cur.length; place++) {
        // The nearest copy of the digit the target needs at this place.
        let nearest = place;
        while (cur[nearest] !== target[place]) nearest++;
        const moves = nearest - place;
        for (let p = nearest; p > place; p--) {
            [cur[p - 1], cur[p]] = [cur[p], cur[p - 1]];
        }
        swaps += moves;
    }
    return swaps;
}

// Rewrite a in place as the next larger arrangement of its digits.
function nextArrangement(a) {
    const last = a.length - 1;
    let i = last - 1;
    while (a[i] >= a[i + 1]) i--;
    const tail = i + 1;
    let j = last;
    while (a[j] <= a[i]) j--;
    [a[i], a[j]] = [a[j], a[i]];
    for (let lo = tail, hi = last; lo < hi; lo++, hi--) {
        [a[lo], a[hi]] = [a[hi], a[lo]];
    }
}
