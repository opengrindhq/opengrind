/**
 * @param {number[]} nums
 * @return {number}
 */
function maximumPrimeDifference(nums) {
    // Trial division is enough for values up to 100.
    const isPrime = (v) => {
        if (v < 2) return false;
        for (let d = 2; d * d <= v; d++) {
            if (v % d === 0) return false;
        }
        return true;
    };
    let first = 0, last = nums.length - 1;
    while (!isPrime(nums[first])) first++;
    while (!isPrime(nums[last])) last--;
    return last - first;
}
