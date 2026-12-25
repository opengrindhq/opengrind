function survivedRobotsHealths(positions, healths, directions) {
    const health = healths.slice();
    const order = Array.from({ length: positions.length }, (_, i) => i);
    order.sort((a, b) => positions[a] - positions[b]);
    const pending = []; // indices of right-moving robots still in play; the nearest one is last
    for (const i of order) {
        if (directions[i] === 'R') {
            pending.push(i);
            continue;
        }
        // A left-moving robot meets the nearest right-moving robots first.
        while (pending.length > 0 && health[i] > 0) {
            const top = pending[pending.length - 1];
            const waiting = health[top];
            const arriving = health[i];
            if (waiting < arriving) {
                pending.pop();
                health[top] = 0;
                health[i] = arriving - 1;
            } else if (waiting > arriving) {
                health[top] = waiting - 1;
                health[i] = 0;
            } else {
                pending.pop();
                health[top] = 0;
                health[i] = 0;
            }
        }
    }
    return health.filter((h) => h > 0);
}
