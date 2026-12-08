class Excel {
    /**
     * @param {number} height
     * @param {string} width
     */
    constructor(height, width) {
        // Cells are keyed as row * 32 + column. A plain cell holds a number; a formula holds the cells
        // it names, one entry for each time a cell is named.
        this.plain = new Map();
        this.formulas = new Map();
    }

    static key(row, column) {
        return row * 32 + column;
    }

    static keyOf(name) {
        return Excel.key(Number(name.slice(1)), name.charCodeAt(0) - 64);
    }

    valueOf(cell, memo) {
        if (memo.has(cell)) return memo.get(cell);
        let total = 0;
        if (this.formulas.has(cell)) {
            for (const c of this.formulas.get(cell)) total += this.valueOf(c, memo);
        } else if (this.plain.has(cell)) {
            total = this.plain.get(cell);
        }
        memo.set(cell, total);
        return total;
    }

    /**
     * @param {number} row
     * @param {string} column
     * @param {number} val
     * @return {void}
     */
    set(row, column, val) {
        const cell = Excel.key(row, column.charCodeAt(0) - 64);
        this.formulas.delete(cell);
        this.plain.set(cell, val);
    }

    /**
     * @param {number} row
     * @param {string} column
     * @return {number}
     */
    get(row, column) {
        return this.valueOf(Excel.key(row, column.charCodeAt(0) - 64), new Map());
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
            const colon = item.indexOf(':');
            if (colon < 0) {
                named.push(Excel.keyOf(item));
            } else {
                const a = item.slice(0, colon);
                const b = item.slice(colon + 1);
                const c1 = a.charCodeAt(0) - 64;
                const c2 = b.charCodeAt(0) - 64;
                for (let r = Number(a.slice(1)); r <= Number(b.slice(1)); r++) {
                    for (let c = c1; c <= c2; c++) named.push(Excel.key(r, c));
                }
            }
        }
        const cell = Excel.key(row, column.charCodeAt(0) - 64);
        this.plain.delete(cell);
        this.formulas.set(cell, named);
        return this.valueOf(cell, new Map());
    }
}
