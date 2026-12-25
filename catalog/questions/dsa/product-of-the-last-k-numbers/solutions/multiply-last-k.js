class ProductOfNumbers {
    constructor() {
        this.stream = [];  // every number added
    }

    add(num) {
        this.stream.push(num);
    }

    getProduct(k) {
        let product = 1;
        for (let i = this.stream.length - k; i < this.stream.length; i++) {
            product *= this.stream[i];
        }
        return product;
    }
}
