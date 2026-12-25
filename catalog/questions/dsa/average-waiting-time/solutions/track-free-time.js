function averageWaitingTime(customers) {
    let freeAt = 0, total = 0;
    for (const [arrival, cookTime] of customers) {
        const start = Math.max(freeAt, arrival);
        freeAt = start + cookTime;
        const wait = freeAt - arrival;
        total += wait;
    }
    return total / customers.length;
}
