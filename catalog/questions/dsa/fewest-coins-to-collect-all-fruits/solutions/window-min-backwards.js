function minimumCoins(prices) {
    const n = prices.length;
    const cost = new Array(n + 2).fill(0);
    // Oldest candidate (largest fruit number) at the head; costs rise towards the tail.
    const window = [n + 1];
    let head = 0;
    for (let f = n; f >= 1; f--) {
        if (f < n) {
            while (window.length > head && cost[window[window.length - 1]] >= cost[f + 1]) {
                window.pop();
            }
            window.push(f + 1);
        }
        while (window[head] > 2 * f + 1) {
            head++;
        }
        cost[f] = prices[f - 1] + cost[window[head]];
    }
    return cost[1];
}
