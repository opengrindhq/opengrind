function mostExpensivePerCategory(categories, names, prices) {
    const best = new Map();
    for (let i = 0; i < categories.length; i++) {
        const b = best.get(categories[i]);
        if (b === undefined || prices[i] > prices[b]) {
            best.set(categories[i], i);
        }
    }
    const out = [];
    for (const i of best.values()) {
        out.push([categories[i], names[i], String(prices[i])]);
    }
    return out;
}
