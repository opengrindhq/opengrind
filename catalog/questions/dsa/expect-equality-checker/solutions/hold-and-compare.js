class Expect {
    /**
     * @param {number} val
     */
    constructor(val) {
        this.val = val;
    }

    /**
     * @param {number} other
     * @return {string}
     */
    toBe(other) {
        return this.val === other ? "true" : "Not Equal";
    }

    /**
     * @param {number} other
     * @return {string}
     */
    notToBe(other) {
        return this.val !== other ? "true" : "Equal";
    }
}
