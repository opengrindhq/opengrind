const MOD = 1000000007;

class Memoizer {
    constructor() {
        this.count = 0;
        this.fib = this.memoize((n) => {
            if (n < 2) return n;
            // The recursive steps go through the cached wrapper.
            return (this.fib(n - 1) + this.fib(n - 2)) % MOD;
        });
    }

    memoize(fn) {
        const cache = new Map();
        return (...args) => {
            // The whole argument list makes the key, so f(1, 2) and f(2, 1) differ.
            const key = args.join(",");
            if (cache.has(key)) return cache.get(key);
            this.count++;
            const result = fn(...args);
            cache.set(key, result);
            return result;
        };
    }

    /**
     * @param {number} n
     * @return {number}
     */
    call(n) {
        return this.fib(n);
    }

    /**
     * @return {number}
     */
    computeCount() {
        return this.count;
    }
}
