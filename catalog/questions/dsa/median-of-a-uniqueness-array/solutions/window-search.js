/**
 * @param {number[]} nums
 * @return {number}
 */
function medianOfUniquenessArray(nums) {
    const n = nums.length;
    let size = 1;
    for (const x of nums) size = Math.max(size, x + 1);
    const subarrays = n * (n + 1) / 2;
    // The median's place in the sorted list, counted from 1: the smaller of two middle entries.
    const place = Math.floor((subarrays - 1) / 2) + 1;

    let low = 1, high = new Set(nums).size;
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        // Count the subarrays with at most mid different values.
        const seen = new Int32Array(size);
        let distinct = 0, left = 0, count = 0;
        for (let right = 0; right < n; right++) {
            const x = nums[right];
            if (seen[x] === 0) distinct++;
            seen[x]++;
            while (distinct > mid) {
                const gone = nums[left];
                seen[gone]--;
                if (seen[gone] === 0) distinct--;
                left++;
            }
            const width = right - left + 1;
            count += width;
        }
        if (count >= place) high = mid;
        else low = mid + 1;
    }
    return low;
}
