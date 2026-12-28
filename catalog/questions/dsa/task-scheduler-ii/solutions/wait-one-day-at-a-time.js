function taskSchedulerII(tasks, space) {
    // Day by day: a task waits while its type is still resting.
    let day = 0;
    const readyOn = new Map();
    for (const task of tasks) {
        const ready = readyOn.get(task) ?? 1;
        let today = day + 1;
        while (today < ready) {
            today += 1;
        }
        day = today;
        readyOn.set(task, day + space + 1);
    }
    return day;
}
