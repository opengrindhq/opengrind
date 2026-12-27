class Solution {
    /**
     * @param {number} radius
     * @param {number} xCenter
     * @param {number} yCenter
     */
    constructor(radius, xCenter, yCenter) {
        this.radius = radius;
        this.xCenter = xCenter;
        this.yCenter = yCenter;
    }

    /**
     * @return {number[]}
     */
    randPoint() {
        const limit = this.radius * this.radius;
        while (true) {
            // A point of the square around the circle, measured from the centre.
            const x = (2 * Math.random() - 1) * this.radius;
            const y = (2 * Math.random() - 1) * this.radius;
            const squared = x * x + y * y;
            if (squared <= limit) {
                return [this.xCenter + x, this.yCenter + y];
            }
        }
    }
}
