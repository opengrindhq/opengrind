/**
 * @param {string} initialCurrency
 * @param {string[][]} pairs1
 * @param {number[]} rates1
 * @param {string[][]} pairs2
 * @param {number[]} rates2
 * @return {number}
 */
function maxAmount(initialCurrency, pairs1, rates1, pairs2, rates2) {
    const amountsFromStart = (pairs, rates) => {
        const graph = new Map();
        const link = (from, to, rate) => {
            if (!graph.has(from)) graph.set(from, []);
            graph.get(from).push([to, rate]);
        };
        pairs.forEach(([a, b], i) => {
            link(a, b, rates[i]);
            link(b, a, 1 / rates[i]);
        });
        const value = new Map([[initialCurrency, 1.0]]);
        const stack = [initialCurrency];
        while (stack.length > 0) {
            const cur = stack.pop();
            for (const [next, rate] of graph.get(cur) || []) {
                if (!value.has(next)) {
                    value.set(next, value.get(cur) * rate);
                    stack.push(next);
                }
            }
        }
        return value;
    };
    const day1 = amountsFromStart(pairs1, rates1);
    const day2 = amountsFromStart(pairs2, rates2);
    let best = 1.0;
    for (const [currency, amount] of day1) {
        if (day2.has(currency)) best = Math.max(best, amount / day2.get(currency));
    }
    return best;
}
