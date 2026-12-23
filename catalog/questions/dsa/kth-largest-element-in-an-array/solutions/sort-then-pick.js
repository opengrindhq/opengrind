function findKthLargest(nums, k) {
    const ordered = [...nums].sort((a, b) => b - a);
    return ordered[k - 1];
}
