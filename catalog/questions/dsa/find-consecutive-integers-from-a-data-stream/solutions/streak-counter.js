class DataStream {
    /**
     * @param {number} value
     * @param {number} k
     */
    constructor(value, k) {
        this.value = value;
        this.k = k;
        this.run = 0;  // how many numbers in a row, ending with the newest, equal value
    }

    /**
     * @param {number} num
     * @return {boolean}
     */
    consec(num) {
        this.run = num === this.value ? this.run + 1 : 0;
        return this.run >= this.k;
    }
}
