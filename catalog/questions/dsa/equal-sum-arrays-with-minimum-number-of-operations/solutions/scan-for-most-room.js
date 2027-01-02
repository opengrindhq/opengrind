function minOperations(nums1, nums2) {
    let sum1 = nums1.reduce((a, b) => a + b, 0);
    let sum2 = nums2.reduce((a, b) => a + b, 0);
    if (sum1 > sum2) {
        [nums1, nums2] = [nums2, nums1];
        [sum1, sum2] = [sum2, sum1];
    }
    // nums1 now has the smaller sum and will grow; nums2 will shrink.
    let gap = sum2 - sum1;
    // rooms[i] is the most of the gap that changing value i can close.
    const rooms = [...nums1.map((x) => 6 - x), ...nums2.map((x) => x - 1)];
    let ops = 0;
    while (gap > 0) {
        let pick = 0;
        for (let i = 0; i < rooms.length; i++) {
            if (rooms[i] > rooms[pick]) pick = i;
        }
        const room = rooms[pick];
        if (room === 0) return -1;
        rooms[pick] = 0;
        const move = Math.min(room, gap);
        gap -= move;
        ops++;
    }
    return ops;
}
