function* permutations(order, start = 0) {
    if (start === order.length) {
        yield order;
        return;
    }
    for (let i = start; i < order.length; i++) {
        [order[start], order[i]] = [order[i], order[start]];
        yield* permutations(order, start + 1);
        [order[start], order[i]] = [order[i], order[start]];
    }
}

function maxPrefixMexSum(arr) {
    let best = 0;
    for (const order of permutations([...arr])) {
        const seen = new Set();
        let mex = 0;
        let total = 0;
        for (const value of order) {
            seen.add(value);
            while (seen.has(mex)) mex++;
            total += mex;
        }
        best = Math.max(best, total);
    }
    return best;
}
