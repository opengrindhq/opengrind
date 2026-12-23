class StockSpanner {
    constructor() {
        // Each entry is [price, span it covers]. Prices strictly decrease from bottom to top.
        this.stack = [];
    }

    /**
     * @param {number} price
     * @return {number}
     */
    next(price) {
        let span = 1;
        // Runs that today covers are absorbed into today's run, so they are never needed again.
        while (this.stack.length > 0 && this.stack[this.stack.length - 1][0] <= price) {
            const days = this.stack.pop()[1];
            span += days;
        }
        this.stack.push([price, span]);
        return span;
    }
}
