class Cashier {
    constructor(n, discount, products, prices) {
        this.n = n;
        this.discount = discount;
        this.served = 0;
        this.price = new Map();
        products.forEach((p, i) => this.price.set(p, prices[i]));
    }

    getBill(product, amount) {
        this.served++;
        let bill = 0;
        product.forEach((p, j) => { bill += this.price.get(p) * amount[j]; });
        if (this.served % this.n === 0) bill = bill * (100 - this.discount) / 100;
        return bill;
    }
}
