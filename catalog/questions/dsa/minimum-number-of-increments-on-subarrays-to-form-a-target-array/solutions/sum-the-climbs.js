function minNumberOperations(target) {
    let total = 0, previous = 0;
    for (const value of target) {
        if (value > previous) {
            total += value - previous;
        }
        previous = value;
    }
    return total;
}
