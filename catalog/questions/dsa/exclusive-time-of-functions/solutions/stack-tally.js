/**
 * @param {number} n
 * @param {string[]} logs
 * @return {number[]}
 */
function exclusiveTime(n, logs) {
    const times = new Array(n).fill(0);
    const running = [];
    let free = 0;  // the first time not yet charged to any call
    for (const log of logs) {
        const [id, kind, time] = log.split(":");
        const fid = Number(id);
        const t = Number(time);
        if (kind === "start") {
            if (running.length > 0) times[running[running.length - 1]] += t - free;
            running.push(fid);
            free = t;
        } else {
            times[running.pop()] += t - free + 1;
            free = t + 1;
        }
    }
    return times;
}
