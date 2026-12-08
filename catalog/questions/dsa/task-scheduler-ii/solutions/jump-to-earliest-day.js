function taskSchedulerII(tasks, space) {
    let day = 0;
    const lastDay = new Map();
    for (const task of tasks) {
        day += 1;
        if (lastDay.has(task)) {
            day = Math.max(day, lastDay.get(task) + space + 1);
        }
        lastDay.set(task, day);
    }
    return day;
}
