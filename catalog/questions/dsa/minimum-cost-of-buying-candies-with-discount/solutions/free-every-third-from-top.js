function minimumCost(cost) {
    const ordered = [...cost].sort((a, b) => b - a);
    let total = 0;
    for (let i = 0; i < ordered.length; i++) {
        if (i % 3 !== 2) {
            total += ordered[i];
        }
    }
    return total;
}
