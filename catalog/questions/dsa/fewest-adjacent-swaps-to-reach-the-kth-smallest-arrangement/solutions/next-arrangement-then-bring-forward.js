/**
 * @param {string} num
 * @param {number} k
 * @return {number}
 */
function getMinSwaps(num, k) {
    const target = num.split('');
    for (let step = 0; step < k; step++) {
        nextArrangement(target);
    }
    const cur = num.split('');
    let swaps = 0;
    for (let i = 0; i < cur.length; i++) {
        // The nearest copy of the digit the target needs at position i.
        let j = i;
        while (cur[j] !== target[i]) j++;
        for (; j > i; j--) {
            [cur[j - 1], cur[j]] = [cur[j], cur[j - 1]];
            swaps++;
        }
    }
    return swaps;
}

// Rewrite a in place as the next larger arrangement of its digits.
function nextArrangement(a) {
    let i = a.length - 2;
    while (a[i] >= a[i + 1]) i--;
    let j = a.length - 1;
    while (a[j] <= a[i]) j--;
    [a[i], a[j]] = [a[j], a[i]];
    for (let l = i + 1, r = a.length - 1; l < r; l++, r--) {
        [a[l], a[r]] = [a[r], a[l]];
    }
}
