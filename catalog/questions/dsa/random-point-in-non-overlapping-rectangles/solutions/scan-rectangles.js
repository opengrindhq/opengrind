class Solution {
    /**
     * @param {number[][]} rects
     */
    constructor(rects) {
        this.rects = rects;
        this.total = 0;
        for (const [a, b, x, y] of rects) {
            this.total += (x - a + 1) * (y - b + 1);
        }
    }

    /**
     * @return {number[]}
     */
    pick() {
        const r = Math.floor(Math.random() * this.total);
        let offset = r;  // how far past the start of this rectangle's numbers r is
        for (const [a, b, x, y] of this.rects) {
            const width = x - a + 1, height = y - b + 1;
            const size = width * height;
            if (offset < size) {
                const across = offset % width;
                const up = Math.floor(offset / width);
                return [a + across, b + up];
            }
            offset -= size;
        }
    }
}
