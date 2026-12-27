class Spreadsheet {
    /**
     * @param {number} rows
     */
    constructor(rows) {
        // Only cells that were set are stored; every other cell reads as 0.
        this.cells = new Map();
    }

    /**
     * @param {string} cell
     * @param {number} value
     * @return {void}
     */
    setCell(cell, value) {
        this.cells.set(cell, value);
    }

    /**
     * @param {string} cell
     * @return {void}
     */
    resetCell(cell) {
        this.cells.delete(cell);
    }

    /**
     * @param {string} formula
     * @return {number}
     */
    getValue(formula) {
        // Drop the "=", then split "X+Y" into its two terms.
        const terms = formula.slice(1).split("+");
        let total = 0;
        for (const term of terms) {
            let number;
            if (term[0] >= "0" && term[0] <= "9") {
                number = Number(term);
            } else {
                number = this.cells.get(term) ?? 0;
            }
            total += number;
        }
        return total;
    }
}
