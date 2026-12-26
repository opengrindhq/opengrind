class Solution {
    /**
     * @param {number[][]} rects
     */
    constructor(rects) {
        // Every covered point goes into one list, so a uniform choice from the list is a uniform point.
        this.points = [];
        for (const [a, b, x, y] of rects) {
            for (let u = a; u <= x; u++) {
                for (let v = b; v <= y; v++) {
                    this.points.push([u, v]);
                }
            }
        }
    }

    /**
     * @return {number[]}
     */
    pick() {
        return this.points[Math.floor(Math.random() * this.points.length)];
    }
}
