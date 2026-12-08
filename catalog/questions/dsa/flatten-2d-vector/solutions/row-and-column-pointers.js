class Vector2D {
    constructor(vec) {
        this.rows = vec;
        this.row = 0;
        this.col = 0;
    }

    // Move past rows with no values left, empty rows included.
    skipFinished() {
        while (this.row < this.rows.length && this.col === this.rows[this.row].length) {
            this.row++;
            this.col = 0;
        }
    }

    next() {
        this.skipFinished();
        return this.rows[this.row][this.col++];
    }

    hasNext() {
        this.skipFinished();
        return this.row < this.rows.length;
    }
}
