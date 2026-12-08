/**
 * @param {number[]} price
 * @param {number[][]} special
 * @param {number[]} needs
 * @return {number}
 */
function shoppingOffers(price, special, needs) {
    const n = price.length;
    const cache = new Map();

    const cheapest = (left) => {
        const key = left.join(',');
        if (cache.has(key)) return cache.get(key);
        let best = 0;
        for (let i = 0; i < n; i++) best += price[i] * left[i];
        for (const offer of special) {
            if (left.every((c, i) => c >= offer[i])) {
                const rest = left.map((c, i) => c - offer[i]);
                best = Math.min(best, offer[n] + cheapest(rest));
            }
        }
        cache.set(key, best);
        return best;
    };

    return cheapest(needs);
}
