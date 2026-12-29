/**
 * @param {number[]} times
 * @param {number} orders
 * @return {number}
 */
function minDays(times, orders) {
    // Try every day in turn, counting the items finished by then.
    let day = 0;
    while (true) {
        day++;
        let made = 0;
        for (const t of times) made += Math.floor(day / t);  // whole items this machine has finished
        if (made >= orders) return day;
    }
}
