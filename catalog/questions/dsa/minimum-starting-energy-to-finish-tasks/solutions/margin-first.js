function minimumEffort(tasks) {
    // A task's margin is the energy it needs but doesn't spend. The widest margin goes first,
    // while the least has been spent.
    const order = tasks.slice().sort((a, b) => (b[1] - b[0]) - (a[1] - a[0]));
    let best = 0, spent = 0;
    for (const [actual, minimum] of order) {
        const need = spent + minimum;
        best = Math.max(best, need);
        spent += actual;
    }
    return best;
}
