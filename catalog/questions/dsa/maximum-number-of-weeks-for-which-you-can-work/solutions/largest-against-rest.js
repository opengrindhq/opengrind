function numberOfWeeks(milestones) {
    let total = 0;
    let largest = 0;
    for (let i = 0; i < milestones.length; i++) {
        const count = milestones[i];
        total += count;
        largest = Math.max(largest, count);
    }
    const rest = total - largest;
    // Two weeks on the largest project need a week on another one between them,
    // so it gets at most rest + 1 weeks, next to the rest weeks of the others.
    const mostApart = 2 * rest + 1;
    return Math.min(total, mostApart);
}
