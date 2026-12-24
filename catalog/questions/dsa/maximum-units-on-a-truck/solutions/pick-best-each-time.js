/**
 * @param {number[][]} boxTypes
 * @param {number} truckSize
 * @return {number}
 */
function maximumUnits(boxTypes, truckSize) {
    const unused = boxTypes.map((_, i) => i);
    let total = 0, loaded = 0;
    while (unused.length > 0 && loaded < truckSize) {
        let at = 0;
        for (let k = 1; k < unused.length; k++) {
            if (boxTypes[unused[k]][1] > boxTypes[unused[at]][1]) {
                at = k;
            }
        }
        const best = unused[at];
        unused.splice(at, 1);
        const [count, units] = boxTypes[best];
        const room = truckSize - loaded;
        const take = Math.min(count, room);
        const gain = take * units;
        total += gain;
        loaded += take;
    }
    return total;
}
