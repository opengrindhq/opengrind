/**
 * @param {string} s
 * @return {number}
 */
function maxProduct(s) {
    const n = s.length;
    // ends[i], starts[i]: the longest odd palindrome that ends, or starts, at place i. A single letter always does.
    const ends = new Array(n).fill(1);
    const starts = new Array(n).fill(1);
    for (let center = 0; center < n; center++) {
        let radius = 0;
        while (center - radius - 1 >= 0 && center + radius + 1 < n && s[center - radius - 1] === s[center + radius + 1]) {
            radius++;
            const length = 2 * radius + 1;
            ends[center + radius] = Math.max(ends[center + radius], length);
            starts[center - radius] = Math.max(starts[center - radius], length);
        }
    }

    // left[i]: the longest inside s[0..i]. right[i]: the longest inside s[i..n-1].
    const left = ends.slice();
    for (let i = 1; i < n; i++) left[i] = Math.max(left[i - 1], ends[i]);
    const right = starts.slice();
    for (let i = n - 2; i >= 0; i--) right[i] = Math.max(right[i + 1], starts[i]);

    let best = 0;
    for (let cut = 0; cut + 1 < n; cut++) {
        // The first piece stays in s[0..cut], the second in s[cut+1..n-1].
        const before = left[cut], after = right[cut + 1];
        const product = before * after;
        best = Math.max(best, product);
    }
    return best;
}
