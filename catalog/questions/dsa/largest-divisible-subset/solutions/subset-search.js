/**
 * @param {number[]} nums
 * @return {number[]}
 */
function largestDivisibleSubset(nums) {
    const n = nums.length;
    let best = [];
    // Each bit of mask says whether that number is in the subset.
    for (let mask = 1; mask < 2 ** n; mask++) {
        const combo = nums.filter((_, i) => Math.floor(mask / 2 ** i) % 2 === 1);
        if (combo.length > best.length && everyPairDivides(combo)) best = combo;
    }
    return best;
}

function everyPairDivides(combo) {
    for (let i = 0; i < combo.length; i++) {
        for (let j = i + 1; j < combo.length; j++) {
            const a = combo[i], b = combo[j];
            if (a % b !== 0 && b % a !== 0) return false;
        }
    }
    return true;
}
