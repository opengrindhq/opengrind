function minimumCost(cost) {
    const ordered = [...cost].sort((a, b) => b - a);
    let total = 0;
    for (let i = 0; i < ordered.length; i++) {
        const price = ordered[i];
        const spot = i % 3;  // its place in the deal: 0 and 1 are paid for, 2 is free
        if (spot !== 2) {
            total += price;
        }
    }
    return total;
}
