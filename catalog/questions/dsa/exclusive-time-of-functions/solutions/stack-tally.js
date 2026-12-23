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
            if (running.length > 0) {
                const owner = running[running.length - 1];
                const charged = t - free;
                times[owner] += charged;
            }
            running.push(fid);
            free = t;
        } else {
            const owner = running.pop();
            const charged = t - free + 1;
            times[owner] += charged;
            free = t + 1;
        }
    }
    return times;
}
