function averageWaitingTime(customers) {
    let freeAt = 0, total = 0;
    for (const [arrival, prep] of customers) {
        const start = Math.max(freeAt, arrival);
        freeAt = start + prep;
        total += freeAt - arrival;
    }
    return total / customers.length;
}
