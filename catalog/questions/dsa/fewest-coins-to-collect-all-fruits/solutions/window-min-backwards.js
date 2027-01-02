function minimumCoins(prices) {
    const n = prices.length;
    // cost[f] is the fewest coins to own fruits f up to n, given that fruit f is bought. Past the end, cost is 0.
    const cost = new Array(n + 2).fill(0);
    // Candidates for the next purchase, oldest (largest number) at the head. Costs rise towards the tail.
    const window = [n + 1];
    let head = 0;
    for (let f = n; f >= 1; f--) {
        const price = prices[f - 1];
        const reach = Math.min(2 * f + 1, n + 1); // the next purchase comes no later than this; n + 1 means there is none
        if (f < n) {
            const newer = f + 1;
            while (window.length > head && cost[window[window.length - 1]] >= cost[newer]) {
                window.pop(); // no cheaper than newer, and it goes out of reach sooner
            }
            window.push(newer);
        }
        while (window[head] > reach) {
            head++; // out of reach for f, and for every smaller fruit too
        }
        const pick = window[head];
        const total = price + cost[pick];
        cost[f] = total;
    }
    return cost[1];
}
