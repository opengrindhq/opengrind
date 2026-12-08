class Solution {
    /**
     * @param {number[]} w
     */
    constructor(w) {
        this.prefix = [];
        let total = 0;
        for (const x of w) {
            total += x;
            this.prefix.push(total);
        }
        this.total = total;
    }

    /**
     * @return {number}
     */
    pickIndex() {
        // Every index owns as many numbers from 1 to the total as its weight, so a random number lands in its stretch.
        const r = 1 + Math.floor(Math.random() * this.total);
        let low = 0, high = this.prefix.length - 1;
        while (low < high) {
            const mid = Math.floor((low + high) / 2);
            if (this.prefix[mid] >= r) {
                high = mid;
            } else {
                low = mid + 1;
            }
        }
        return low;
    }
}
