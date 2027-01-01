/**
 * @param {number[]} nums
 * @return {number}
 */
function countPairs(nums) {
    // Every value one swap of two digits can make from x.
    function oneSwap(x) {
        const digits = String(x).split("");
        const made = [];
        for (let a = 0; a < digits.length - 1; a++) {
            for (let b = a + 1; b < digits.length; b++) {
                const swapped = digits.slice();
                [swapped[a], swapped[b]] = [swapped[b], swapped[a]];
                made.push(parseInt(swapped.join(""), 10));
            }
        }
        return made;
    }

    let count = 0;
    for (let i = 0; i < nums.length - 1; i++) {
        for (let j = i + 1; j < nums.length; j++) {
            const x = nums[i];
            const y = nums[j];
            const fromX = oneSwap(x);
            const fromY = oneSwap(y);
            // One swap on either side is enough; a swap on both sides is not allowed.
            if (x === y || fromX.includes(y) || fromY.includes(x)) count++;
        }
    }
    return count;
}
