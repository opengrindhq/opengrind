function minGroupsForValidAssignment(balls) {
    const seen = new Map();
    for (const ball of balls) {
        seen.set(ball, (seen.get(ball) || 0) + 1);
    }
    const counts = [...seen.values()];
    const smallest = counts.reduce((a, b) => Math.min(a, b));
    let best = balls.length;
    for (let size = 1; size <= smallest; size++) {
        const most = size + 1;
        let total = 0;
        let fits = true;
        for (const count of counts) {
            const boxes = Math.floor((count + size) / most);
            total += boxes;
            const spare = count - boxes * size;
            if (spare < 0) {
                fits = false;
                break;
            }
        }
        if (fits) {
            best = Math.min(best, total);
        }
    }
    return best;
}
