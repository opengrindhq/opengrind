function maxTaskAssign(tasks, workers, pills, strength) {
    const sortedTasks = [...tasks].sort((a, b) => a - b);
    const sortedWorkers = [...workers].sort((a, b) => a - b);
    const m = sortedWorkers.length;

    // No pills left to place: from the weakest worker up, each takes the easiest task left if they can.
    const countDone = (line) => {
        let nextTask = 0;
        for (const w of line) {
            if (nextTask < sortedTasks.length && sortedTasks[nextTask] <= w) nextTask++;
        }
        return nextTask;
    };

    let best = 0;
    for (let choice = 0; choice < 2 ** m; choice++) {
        // Bit i of choice says whether worker i gets a pill.
        const chosen = [];
        for (let i = 0; i < m; i++) {
            if (Math.floor(choice / 2 ** i) % 2 === 1) chosen.push(i);
        }
        if (chosen.length !== pills) continue;
        const boosted = [...sortedWorkers];
        for (const i of chosen) boosted[i] += strength;
        boosted.sort((a, b) => a - b);
        const done = countDone(boosted);
        best = Math.max(best, done);
    }
    return best;
}
