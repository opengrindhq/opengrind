/**
 * @param {number[]} houses
 * @param {number[]} heaters
 * @return {number}
 */
function findRadius(houses, heaters) {
    let radius = 0;
    for (const house of houses) {
        let nearest = Infinity;
        for (const heater of heaters) {
            const distance = Math.abs(house - heater);
            nearest = Math.min(nearest, distance);
        }
        radius = Math.max(radius, nearest);
    }
    return radius;
}
