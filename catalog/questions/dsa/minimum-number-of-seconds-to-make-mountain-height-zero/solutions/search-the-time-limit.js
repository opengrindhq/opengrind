/**
 * @param {number} mountainHeight
 * @param {number[]} workerTimes
 * @return {number}
 */
function minNumberOfSeconds(mountainHeight, workerTimes) {
    const fullBlock = mountainHeight * (mountainHeight + 1) / 2;

    // The largest block x with time * (1 + 2 + ... + x) <= seconds, capped at the mountain height.
    const mostMetres = (seconds, time) => {
        const budget = (seconds - seconds % time) / time;
        if (budget >= fullBlock) {
            return mountainHeight;
        }
        let x = Math.floor((Math.sqrt(8 * budget + 1) - 1) / 2);
        while (x * (x + 1) / 2 > budget) {
            x--;
        }
        while ((x + 1) * (x + 2) / 2 <= budget) {
            x++;
        }
        return x;
    };

    const canFinish = (seconds) => {
        let cleared = 0;
        for (const time of workerTimes) {
            cleared += mostMetres(seconds, time);
            if (cleared >= mountainHeight) {
                return true;
            }
        }
        return false;
    };

    let low = 0;
    let high = Math.min(...workerTimes) * fullBlock;
    while (low < high) {
        const mid = low + Math.floor((high - low) / 2);
        if (canFinish(mid)) {
            high = mid;
        } else {
            low = mid + 1;
        }
    }
    return low;
}
