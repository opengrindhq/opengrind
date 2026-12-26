function minCost(price) {
    const n = price.length;

    function cheapestFrom(i) {
        if (i === n - 1) return 0;
        let cheapest = Infinity;
        for (let j = i + 1; j < n; j++) {
            cheapest = Math.min(cheapest, price[i][j] + cheapestFrom(j));
        }
        return cheapest;
    }

    return cheapestFrom(0);
}
