/**
 * @param {number[]} nums
 * @return {number}
 */
function medianOfUniquenessArray(nums) {
    const n = nums.length;
    let size = 1;
    for (const x of nums) size = Math.max(size, x + 1);
    const present = new Uint8Array(size);
    let distinct = 0;
    for (const x of nums) {
        if (!present[x]) {
            present[x] = 1;
            distinct++;
        }
    }
    const total = n * (n + 1) / 2;
    // The median's place in the sorted list, counted from 1: the smaller of two middle entries.
    const target = Math.floor((total - 1) / 2) + 1;
    const countAtMost = (k) => {
        const seen = new Int32Array(size);
        let have = 0, left = 0, count = 0;
        for (let right = 0; right < n; right++) {
            if (seen[nums[right]] === 0) have++;
            seen[nums[right]]++;
            while (have > k) {
                const y = nums[left];
                seen[y]--;
                if (seen[y] === 0) have--;
                left++;
            }
            count += right - left + 1;
        }
        return count;
    };
    let low = 1, high = distinct;
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        if (countAtMost(mid) >= target) high = mid;
        else low = mid + 1;
    }
    return low;
}
