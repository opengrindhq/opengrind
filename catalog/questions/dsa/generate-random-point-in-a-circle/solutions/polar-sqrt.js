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
        // The square root pulls distances toward the rim, matching how the area of each ring grows.
        const distance = this.radius * Math.sqrt(Math.random());
        const angle = 2 * Math.PI * Math.random();
        return [this.xCenter + distance * Math.cos(angle), this.yCenter + distance * Math.sin(angle)];
    }
}
