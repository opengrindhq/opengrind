class Solution {
    /**
     * @param {number[]} w
     */
    constructor(w) {
        this.w = w;
        this.total = 0;
        for (const x of w) this.total += x;
    }

    /**
     * @return {number}
     */
    pickIndex() {
        const r = 1 + Math.floor(Math.random() * this.total);
        let left = r; // how far into the remaining weights the number still has to go
        for (let i = 0; i < this.w.length; i++) {
            const x = this.w[i];
            if (left <= x) return i;
            left -= x;
        }
    }
}
