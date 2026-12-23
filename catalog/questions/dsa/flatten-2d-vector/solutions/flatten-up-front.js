class Vector2D {
    constructor(vec) {
        this.values = []; // every value, in the order it comes out
        for (const row of vec) {
            for (const value of row) {
                this.values.push(value);
            }
        }
        this.pos = 0;
    }

    next() {
        const value = this.values[this.pos];
        this.pos++;
        return value;
    }

    hasNext() {
        return this.pos < this.values.length;
    }
}
