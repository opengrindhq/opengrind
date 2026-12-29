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

    // The metres the crew clears by then. Stops early once they cover the mountain.
    const metresCleared = (seconds) => {
        let total = 0;
        for (const time of workerTimes) {
            total += mostMetres(seconds, time);
            if (total >= mountainHeight) {
                break;
            }
        }
        return total;
    };

    // The fastest worker clearing the whole mountain alone is always enough.
    let low = 0;
    let high = Math.min(...workerTimes) * fullBlock;
    while (low < high) {
        const mid = low + Math.floor((high - low) / 2);
        const cleared = metresCleared(mid);
        if (cleared >= mountainHeight) {
            high = mid;  // mid is enough, so every later second is too; mid may still be the least
        } else {
            low = mid + 1;  // mid is too early, so every earlier second is too
        }
    }
    return low;
}
