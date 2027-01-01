/**
 * @param {number} n
 * @param {number} k
 * @param {number[][]} time
 * @return {number}
 */
function findCrossingTime(n, k, time) {
    const sums = time.map((w) => w[0] + w[2]); // a larger sum is a less efficient worker
    const bank = new Array(k).fill("left");
    const readyAt = new Array(k).fill(0); // the minute each worker finishes its step
    let t = 0;
    let toPick = n;
    let arrived = 0;
    for (;;) {
        let w = -1;
        for (let i = 0; i < k; i++) {
            // Still busy, or no box left to fetch.
            if (readyAt[i] > t || (bank[i] === "left" && toPick === 0)) continue;
            if (w === -1) {
                w = i;
            } else if (bank[i] !== bank[w]) {
                if (bank[i] === "right") w = i; // the right bank goes first
            } else if (sums[i] >= sums[w]) {
                w = i; // a tie goes to the larger number
            }
        }
        if (w === -1) {
            // Nobody can cross yet, so wait for the next worker to finish a step.
            let next = -1;
            for (const minute of readyAt) {
                if (minute > t && (next === -1 || minute < next)) next = minute;
            }
            t = next;
        } else if (bank[w] === "right") {
            t += time[w][2];
            arrived += 1;
            bank[w] = "left";
            readyAt[w] = t + time[w][3];
            if (arrived === n) return t;
        } else {
            t += time[w][0];
            toPick -= 1;
            bank[w] = "right";
            readyAt[w] = t + time[w][1];
        }
    }
}
