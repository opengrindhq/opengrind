function countSubarrays(nums, k) {
    const top = nums.reduce((a, b) => Math.max(a, b));
    const positions = [];
    let total = 0;
    for (let end = 0; end < nums.length; end++) {
        if (nums[end] === top) positions.push(end);
        if (positions.length >= k) total += positions[positions.length - k] + 1;
    }
    return total;
}
