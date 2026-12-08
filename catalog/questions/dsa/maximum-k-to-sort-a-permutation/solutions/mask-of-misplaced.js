function maximumKToSort(nums) {
    let mask = -1;
    let moved = false;
    for (let i = 0; i < nums.length; i++) {
        if (nums[i] !== i) {
            mask &= nums[i];
            moved = true;
        }
    }
    return moved ? mask : 0;
}
