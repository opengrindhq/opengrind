/**
 * @param {number[]} piles
 * @param {number} h
 * @return {number}
 */
function minEatingSpeed(piles, h) {
    let speed = 1;
    while (true) {
        // Each heap takes its bananas divided by the speed, rounded up: a short last hour is still an hour.
        let hours = 0;
        for (const pile of piles) {
            hours += Math.ceil(pile / speed);
        }
        if (hours <= h) {
            return speed;
        }
        speed++;
    }
}
