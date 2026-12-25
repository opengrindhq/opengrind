function minPatches(nums, n) {
    // `sums` holds every total from 0 to n that some of the numbers make.
    const sums = new Set([0]);
    let gap = 1, i = 0, patches = 0;
    while (i < nums.length || gap <= n) {
        let x;
        if (i < nums.length) {
            x = nums[i];
            i++;
        } else {
            x = gap;
            patches++;
        }
        for (const s of [...sums]) {
            if (s + x <= n) sums.add(s + x);
        }
        while (sums.has(gap)) gap++;
    }
    return patches;
}
