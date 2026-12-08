/**
 * @param {number[][]} envelopes
 * @return {number}
 */
function maxEnvelopes(envelopes) {
    // Equal widths sort tallest first, so a tied envelope can never extend a run that started with its twin.
    const ordered = [...envelopes].sort((a, b) => a[0] - b[0] || b[1] - a[1]);
    // tails[k] is the smallest height that ends a nest of k + 1 envelopes.
    const tails = [];
    for (const [, h] of ordered) {
        let lo = 0, hi = tails.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (tails[mid] < h) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        tails[lo] = h;
    }
    return tails.length;
}
