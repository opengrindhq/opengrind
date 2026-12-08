function minimumEffort(tasks) {
    const order = tasks.slice().sort((a, b) => (b[1] - b[0]) - (a[1] - a[0]));
    let best = 0, spent = 0;
    for (const [actual, minimum] of order) {
        best = Math.max(best, spent + minimum);
        spent += actual;
    }
    return best;
}
