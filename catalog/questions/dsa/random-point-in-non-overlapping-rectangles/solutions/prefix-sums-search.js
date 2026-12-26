// JavaScript has no binary search helper for this, so the search is written out.
class Solution {
    /**
     * @param {number[][]} rects
     */
    constructor(rects) {
        this.rects = rects;
        this.totals = [];  // covered points up to and including each rectangle
        let total = 0;
        for (const [a, b, x, y] of rects) {
            total += (x - a + 1) * (y - b + 1);
            this.totals.push(total);
        }
    }

    /**
     * @return {number[]}
     */
    pick() {
        const last = this.totals.length - 1;
        const r = Math.floor(Math.random() * this.totals[last]);
        // The first rectangle whose running total is above r holds the point.
        let lo = 0, hi = last;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (this.totals[mid] > r) hi = mid;
            else lo = mid + 1;
        }
        const [a, b, x, y] = this.rects[lo];
        const offset = r - (lo > 0 ? this.totals[lo - 1] : 0);
        const width = x - a + 1;
        const across = offset % width;
        const up = Math.floor(offset / width);
        return [a + across, b + up];
    }
}
