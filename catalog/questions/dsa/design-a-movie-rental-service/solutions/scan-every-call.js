class MovieRentingSystem {
    /**
     * @param {number} n
     * @param {number[][]} entries
     */
    constructor(n, entries) {
        this.copies = entries; // each copy as [shop, movie, price]
        this.rented = new Set(); // the copies that are out now
    }

    key(shop, movie) {
        return shop * 10001 + movie;
    }

    /**
     * @param {number} movie
     * @return {number[]}
     */
    search(movie) {
        const options = [];
        for (const [shop, m, price] of this.copies) {
            if (m === movie && !this.rented.has(this.key(shop, m))) options.push([price, shop]);
        }
        options.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
        return options.slice(0, 5).map(([, shop]) => shop);
    }

    /**
     * @param {number} shop
     * @param {number} movie
     * @return {void}
     */
    rent(shop, movie) {
        this.rented.add(this.key(shop, movie));
    }

    /**
     * @param {number} shop
     * @param {number} movie
     * @return {void}
     */
    drop(shop, movie) {
        this.rented.delete(this.key(shop, movie));
    }

    /**
     * @return {number[][]}
     */
    report() {
        const options = [];
        for (const [shop, m, price] of this.copies) {
            if (this.rented.has(this.key(shop, m))) options.push([price, shop, m]);
        }
        options.sort((a, b) => a[0] - b[0] || a[1] - b[1] || a[2] - b[2]);
        return options.slice(0, 5).map(([, shop, m]) => [shop, m]);
    }
}
