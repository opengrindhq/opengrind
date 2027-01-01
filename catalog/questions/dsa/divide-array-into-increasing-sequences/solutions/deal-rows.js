function divideIntoIncreasing(nums, k) {
    let groups = 1;
    while (groups * k <= nums.length) {
        const rows = Array.from({ length: groups }, () => []);
        let fits = true;
        for (let i = 0; i < nums.length; i++) {
            const x = nums[i];
            const row = i % groups; // deal the numbers to the rows in turn
            if (rows[row].length > 0 && rows[row][rows[row].length - 1] >= x) {
                fits = false; // this row would stop going up
                break;
            }
            rows[row].push(x);
        }
        if (fits) return "YES";
        groups++;
    }
    return "NO";
}
