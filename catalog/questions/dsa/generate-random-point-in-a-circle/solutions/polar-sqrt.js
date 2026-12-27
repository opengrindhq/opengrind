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
        // The share of the circle's area that lies nearer the centre than this point.
        const share = Math.random();
        const distance = this.radius * Math.sqrt(share);
        const angle = 2 * Math.PI * Math.random();
        return [this.xCenter + distance * Math.cos(angle), this.yCenter + distance * Math.sin(angle)];
    }
}
