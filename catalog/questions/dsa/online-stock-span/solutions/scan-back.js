class StockSpanner {
    constructor() {
        this.prices = [];
    }

    /**
     * @param {number} price
     * @return {number}
     */
    next(price) {
        this.prices.push(price);
        let span = 0;
        let i = this.prices.length - 1;
        while (i >= 0 && this.prices[i] <= price) {
            span += 1;
            i -= 1;
        }
        return span;
    }
}
