const MOD = 1000000007;

class Memoizer {
    constructor() {
        this.cache = new Map();
    }

    /**
     * @param {number} n
     * @return {number}
     */
    call(n) {
        if (this.cache.has(n)) return this.cache.get(n);
        if (n < 2) {
            this.cache.set(n, n);
            return n;
        }
        // The recursion would ask for every k from n down to 0, so fill the
        // missing ones from the bottom: same keys, same count, no deep stack.
        for (let k = 0; k <= n; k++) {
            if (!this.cache.has(k)) {
                const value = k < 2 ? k : (this.cache.get(k - 1) + this.cache.get(k - 2)) % MOD;
                this.cache.set(k, value);
            }
        }
        return this.cache.get(n);
    }

    /**
     * @return {number}
     */
    computeCount() {
        return this.cache.size;
    }
}
