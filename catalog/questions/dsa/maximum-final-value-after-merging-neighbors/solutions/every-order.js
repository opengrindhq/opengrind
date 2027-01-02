function maxFinal(values) {
    if (values.length === 1) return values[0];
    let best = -Infinity;
    for (let taken = 1; taken < values.length - 1; taken++) {
        const joined = values[taken - 1] + values[taken + 1];
        const shorter = [...values.slice(0, taken - 1), joined, ...values.slice(taken + 2)];
        const result = maxFinal(shorter);
        best = Math.max(best, result);
    }
    return best;
}
