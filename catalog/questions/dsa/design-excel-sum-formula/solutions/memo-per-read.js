class Excel {
    /**
     * @param {number} height
     * @param {string} width
     */
    constructor(height, width) {
        this.plain = new Map();     // cell name -> number typed in
        this.formulas = new Map();  // cell name -> cells it names, one entry per time each is named
    }

    valueOf(cell, memo) {
        if (memo.has(cell)) {
            const seen = memo.get(cell);
            return seen;
        }
        if (this.formulas.has(cell)) {
            const parts = [];
            for (const name of this.formulas.get(cell)) parts.push(this.valueOf(name, memo));
            memo.set(cell, parts.reduce((a, b) => a + b, 0));
        } else {
            memo.set(cell, this.plain.has(cell) ? this.plain.get(cell) : 0);
        }
        return memo.get(cell);
    }

    /**
     * @param {number} row
     * @param {string} column
     * @param {number} val
     * @return {void}
     */
    set(row, column, val) {
        const cell = column + row;
        this.formulas.delete(cell);
        this.plain.set(cell, val);
    }

    /**
     * @param {number} row
     * @param {string} column
     * @return {number}
     */
    get(row, column) {
        return this.valueOf(column + row, new Map());
    }

    /**
     * @param {number} row
     * @param {string} column
     * @param {string[]} numbers
     * @return {number}
     */
    sum(row, column, numbers) {
        const named = [];
        for (const item of numbers) {
            if (item.includes(':')) {
                const [first, last] = item.split(':');
                for (let r = Number(first.slice(1)); r <= Number(last.slice(1)); r++) {
                    for (let c = first.charCodeAt(0); c <= last.charCodeAt(0); c++) named.push(String.fromCharCode(c) + r);
                }
            } else {
                named.push(item);
            }
        }
        const cell = column + row;
        this.plain.delete(cell);
        this.formulas.set(cell, named);
        return this.valueOf(cell, new Map());
    }
}
