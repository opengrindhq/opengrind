function minCost(nums) {
    const n = nums.length;
    const later = new Array(n + 4).fill(null);
    for (let j = n; j >= 0; j--) {
        const row = new Array(j + 1).fill(0);
        const tail = n - j;
        for (let c = -1; c < j; c++) {
            let v;
            if (c < 0) {
                if (tail === 0) {
                    v = 0;
                } else if (tail < 3) {
                    v = Math.max(...nums.slice(j));
                } else {
                    const r3 = later[j + 3];
                    v = Math.min(
                        Math.max(nums[j + 1], nums[j + 2]) + r3[j + 1],
                        Math.max(nums[j], nums[j + 2]) + r3[j + 2],
                        Math.max(nums[j], nums[j + 1]) + r3[j + 3]);
                }
            } else {
                if (tail === 0) {
                    v = nums[c];
                } else if (tail === 1) {
                    v = Math.max(nums[c], nums[j]);
                } else {
                    const r2 = later[j + 2];
                    v = Math.min(
                        Math.max(nums[c], nums[j]) + r2[j + 2],
                        Math.max(nums[c], nums[j + 1]) + r2[j + 1],
                        Math.max(nums[j], nums[j + 1]) + r2[c + 1]);
                }
            }
            row[c + 1] = v;
        }
        later[j] = row;
    }
    return later[0][0];
}
