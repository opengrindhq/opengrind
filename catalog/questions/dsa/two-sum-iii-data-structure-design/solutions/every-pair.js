class TwoSum {
    constructor() {
        this.numbers = [];
    }

    /**
     * @param {number} number
     * @return {void}
     */
    add(number) {
        this.numbers.push(number);
    }

    /**
     * @param {number} value
     * @return {boolean}
     */
    find(value) {
        const n = this.numbers.length;
        for (let i = 0; i < n; i++) {
            for (let j = i + 1; j < n; j++) {
                const total = this.numbers[i] + this.numbers[j];
                if (total === value) return true;
            }
        }
        return false;
    }
}
