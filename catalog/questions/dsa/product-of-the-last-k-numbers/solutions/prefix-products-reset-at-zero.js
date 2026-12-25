class ProductOfNumbers {
    constructor() {
        // prefix[i] is the product of the first i numbers added since the last zero.
        this.prefix = [1];
    }

    add(num) {
        if (num === 0) {
            this.prefix = [1];  // nothing can be divided out of 0, so start again
        } else {
            this.prefix.push(this.prefix[this.prefix.length - 1] * num);
        }
    }

    getProduct(k) {
        const start = this.prefix.length - 1 - k;  // how many numbers since the last zero come before the window
        if (start < 0) return 0;  // the window reaches back to the zero
        const newest = this.prefix[this.prefix.length - 1];
        const before = this.prefix[start];  // the product of everything before the window
        return newest / before;
    }
}
