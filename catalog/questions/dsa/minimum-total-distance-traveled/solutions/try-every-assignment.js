function minimumTotalDistance(robot, factory) {
    const room = factory.map(([, limit]) => limit);

    // The least total distance for robot k and every robot after it, with the room left now.
    function assign(k) {
        if (k === robot.length) return 0;
        const x = robot[k];
        let best = Infinity;
        for (let j = 0; j < factory.length; j++) {
            if (room[j] > 0) {
                const pos = factory[j][0];
                room[j]--;
                const walk = Math.abs(x - pos);
                const rest = assign(k + 1);
                const cost = walk + rest;
                room[j]++;
                best = Math.min(best, cost);
            }
        }
        return best;
    }

    return assign(0);
}
