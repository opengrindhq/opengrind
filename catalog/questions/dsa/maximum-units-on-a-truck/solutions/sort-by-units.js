/**
 * @param {number[][]} boxTypes
 * @param {number} truckSize
 * @return {number}
 */
function maximumUnits(boxTypes, truckSize) {
    // Every box takes the same room, so the types with the most units per box go first.
    const sorted = [...boxTypes].sort((a, b) => b[1] - a[1]);
    let total = 0, room = truckSize;
    for (const [count, units] of sorted) {
        const take = Math.min(count, room);
        total += take * units;
        room -= take;
        if (room === 0) {
            break;
        }
    }
    return total;
}
