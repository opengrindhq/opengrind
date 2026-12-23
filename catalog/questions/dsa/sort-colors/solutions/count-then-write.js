function sortColors(nums) {
    const counts = [0, 0, 0];
    for (const value of nums) {
        counts[value]++;
    }
    let k = 0;
    for (let value = 0; value < 3; value++) {
        for (let c = 0; c < counts[value]; c++) {
            nums[k] = value;
            k++;
        }
    }
}
