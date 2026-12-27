class Cashier {
    constructor(n, discount, products, prices) {
        this.n = n;
        this.discount = discount;
        this.served = 0;
        this.price = new Map(); // product ID -> price
        products.forEach((id, i) => this.price.set(id, prices[i]));
    }

    getBill(product, amount) {
        this.served++; // count this customer first, so the first one is number 1
        let bill = 0;
        for (let j = 0; j < product.length; j++) {
            const unit = this.price.get(product[j]);
            const cost = unit * amount[j];
            bill += cost;
        }
        const remainder = this.served % this.n;
        if (remainder === 0) { // served is n, 2n, 3n, ...
            const share = 100 - this.discount; // the percent still paid
            return bill * share / 100;
        }
        return bill;
    }
}
