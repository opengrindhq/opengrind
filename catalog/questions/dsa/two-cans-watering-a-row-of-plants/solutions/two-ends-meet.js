/**
 * @param {number[]} plants
 * @param {number} capacityA
 * @param {number} capacityB
 * @return {number}
 */
function minimumRefill(plants, capacityA, capacityB) {
    let left = 0, right = plants.length - 1;
    let waterA = capacityA, waterB = capacityB;
    let refills = 0;
    while (left < right) {
        if (waterA < plants[left]) {
            waterA = capacityA;
            refills++;
        }
        waterA -= plants[left];
        left++;
        if (waterB < plants[right]) {
            waterB = capacityB;
            refills++;
        }
        waterB -= plants[right];
        right--;
    }
    if (left === right) {
        // Both reach the last plant: the can with more water waters it, and Ann wins a tie.
        const need = plants[left];
        if (waterA >= waterB) {
            if (waterA < need) {
                refills++;
            }
        } else if (waterB < need) {
            refills++;
        }
    }
    return refills;
}
