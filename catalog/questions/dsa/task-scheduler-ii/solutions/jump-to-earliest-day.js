function taskSchedulerII(tasks, space) {
    let day = 0;
    const lastDay = new Map();
    for (const task of tasks) {
        const nextDay = day + 1;
        let ready = 1; // a new type has no rest to wait out
        if (lastDay.has(task)) {
            const last = lastDay.get(task);
            ready = last + space + 1;
        }
        day = Math.max(nextDay, ready);
        lastDay.set(task, day);
    }
    return day;
}
