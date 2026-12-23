/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function subarraysWithKDistinct(nums, k) {
    const atMost = (limit) => {
        if (limit === 0) return 0;
        const counts = new Map();
        let left = 0, total = 0;
        for (let right = 0; right < nums.length; right++) {
            const value = nums[right];
            counts.set(value, (counts.get(value) || 0) + 1);
            while (counts.size > limit) {
                const out = nums[left];
                counts.set(out, counts.get(out) - 1);
                if (counts.get(out) === 0) counts.delete(out);
                left++;
            }
            const width = right - left + 1; // every start from left to right fits
            total += width;
        }
        return total;
    };

    const atMostK = atMost(k);
    const fewer = atMost(k - 1);
    return atMostK - fewer;
}
