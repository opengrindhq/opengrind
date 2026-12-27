class DataStream {
    /**
     * @param {number} value
     * @param {number} k
     */
    constructor(value, k) {
        this.value = value;
        this.k = k;
        this.stream = [];
    }

    /**
     * @param {number} num
     * @return {boolean}
     */
    consec(num) {
        this.stream.push(num);
        const start = this.stream.length - this.k;  // where the last k numbers begin
        if (start < 0) return false;
        for (let i = start; i < this.stream.length; i++) {
            if (this.stream[i] !== this.value) return false;
        }
        return true;
    }
}
