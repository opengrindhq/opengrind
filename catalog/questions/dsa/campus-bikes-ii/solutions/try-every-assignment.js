/**
 * @param {number[][]} workers
 * @param {number[][]} bikes
 * @return {number}
 */
function minTotalDistance(workers, bikes) {
    const n = workers.length, m = bikes.length;
    const used = new Array(m).fill(false);
    let best = -1;

    function place(k, total) {
        if (k === n) {
            if (best < 0 || total < best) best = total;
            return;
        }
        const [wx, wy] = workers[k];
        for (let j = 0; j < m; j++) {
            if (!used[j]) {
                used[j] = true;
                const distance = Math.abs(wx - bikes[j][0]) + Math.abs(wy - bikes[j][1]);
                const reached = total + distance;
                place(k + 1, reached);
                used[j] = false;
            }
        }
    }

    place(0, 0);
    return best;
}
