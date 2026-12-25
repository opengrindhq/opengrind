/**
 * @param {number[]} nums
 * @return {boolean}
 */
function divideArray(nums) {
    const ordered = [...nums].sort((a, b) => a - b); // a sorted copy: equal values end up side by side
    for (let i = 0; i < ordered.length; i += 2) {
        const first = ordered[i];
        const second = ordered[i + 1];
        if (first !== second) {
            return false; // no copy of first is left to be its partner
        }
    }
    return true;
}
