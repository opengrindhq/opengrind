function maxFinal(values) {
    const last = values.length - 1;
    let total = 0;
    for (let i = 0; i <= last; i += 2) {
        // An end can't be removed, so it always counts. Any other value counts only if it helps.
        const isEnd = i === 0 || i === last;
        const gain = isEnd ? values[i] : Math.max(0, values[i]);
        total += gain;
    }
    return total;
}
