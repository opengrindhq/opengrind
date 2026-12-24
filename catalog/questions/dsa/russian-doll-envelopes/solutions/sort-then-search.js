/**
 * @param {number[][]} envelopes
 * @return {number}
 */
function maxEnvelopes(envelopes) {
    // Equal widths go tallest first, so an envelope can never follow one of its own width in a rising run.
    const ordered = [...envelopes].sort((a, b) => a[0] - b[0] || b[1] - a[1]);
    // tails[k] is the smallest outermost height of any nest of k + 1 envelopes so far.
    const tails = [];
    for (const [, h] of ordered) {
        // Binary search for the first height kept that is not smaller than h.
        let lo = 0, hi = tails.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (tails[mid] < h) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        if (lo === tails.length) {
            tails.push(h);
        } else {
            tails[lo] = h;
        }
    }
    return tails.length;
}
