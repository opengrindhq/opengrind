/**
 * @param {number[][]} boxTypes
 * @param {number} truckSize
 * @return {number}
 */
function maximumUnits(boxTypes, truckSize) {
    // Every box takes the same room, so the types with the most units per box go first.
    const ordered = [...boxTypes].sort((a, b) => b[1] - a[1]);
    let total = 0, loaded = 0;
    for (const [count, units] of ordered) {
        const room = truckSize - loaded;
        const take = Math.min(count, room);
        const gain = take * units;
        total += gain;
        loaded += take;
        if (loaded === truckSize) {
            break;
        }
    }
    return total;
}
