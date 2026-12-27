function prioritySchedule(burst, priority) {
    const n = burst.length;
    // Highest priority first; equal priorities keep the lower position first.
    const order = [...Array(n).keys()].sort((a, b) => priority[b] - priority[a] || a - b);
    const waiting = new Array(n).fill(0);
    const turnaround = new Array(n).fill(0);
    let elapsed = 0;
    for (const i of order) {
        waiting[i] = elapsed;
        elapsed += burst[i];
        turnaround[i] = elapsed;
    }
    return [waiting, turnaround];
}
