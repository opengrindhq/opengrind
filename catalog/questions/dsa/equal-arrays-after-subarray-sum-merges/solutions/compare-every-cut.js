/**
 * @param {number[]} a
 * @param {number[]} b
 * @return {number}
 */
function maxEqualLength(a, b) {
    let sumA = 0, sumB = 0;
    for (const x of a) sumA += x;
    for (const y of b) sumB += y;
    if (sumA !== sumB) return -1;
    const cutsA = [];
    let total = 0;
    for (const x of a) {
        total += x;
        cutsA.push(total);
    }
    const cutsB = [];
    total = 0;
    for (const y of b) {
        total += y;
        cutsB.push(total);
    }
    let count = 0;
    for (const cut of cutsB) {
        for (let i = 0; i < cutsA.length; i++) {
            if (cutsA[i] === cut) {
                count++;
                break;
            }
        }
    }
    return count;
}
