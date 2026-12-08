function numberOfWeeks(milestones) {
    let total = 0, largest = 0;
    for (const x of milestones) {
        total += x;
        largest = Math.max(largest, x);
    }
    const rest = total - largest;
    return Math.min(total, 2 * rest + 1);
}
