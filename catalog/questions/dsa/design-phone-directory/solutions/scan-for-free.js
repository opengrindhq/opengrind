class PhoneDirectory {
    /**
     * @param {number} maxNumbers
     */
    constructor(maxNumbers) {
        this.taken = new Array(maxNumbers).fill(false);  // one flag per number: true while it is taken
    }

    /**
     * @return {number}
     */
    get() {
        for (let number = 0; number < this.taken.length; number++) {
            if (!this.taken[number]) {
                this.taken[number] = true;
                return number;
            }
        }
        return -1;
    }

    /**
     * @param {number} number
     * @return {boolean}
     */
    check(number) {
        return !this.taken[number];
    }

    /**
     * @param {number} number
     * @return {void}
     */
    release(number) {
        this.taken[number] = false;
    }
}
