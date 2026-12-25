/**
 * @param {number} n
 * @return {number}
 */
function getMoneyAmount(n) {
    function cost(lo, hi) {
        if (lo === hi) return 0; // one number left: the guess is right, and free
        let cheapest = Infinity;
        for (let x = lo; x <= hi; x++) {
            const below = x > lo ? cost(lo, x - 1) : 0;
            const above = x < hi ? cost(x + 1, hi) : 0;
            const worst = x + Math.max(below, above); // the number may be on the dearer side
            cheapest = Math.min(cheapest, worst);
        }
        return cheapest;
    }

    return cost(1, n);
}
