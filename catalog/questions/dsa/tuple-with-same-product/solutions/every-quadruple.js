function tupleSameProduct(nums) {
    const n = nums.length;
    let count = 0;
    for (let a = 0; a < n; a++) {
        for (let b = 0; b < n; b++) {
            for (let c = 0; c < n; c++) {
                for (let d = 0; d < n; d++) {
                    // The four positions must all be different.
                    const different = a !== b && a !== c && a !== d && b !== c && b !== d && c !== d;
                    if (different && nums[a] * nums[b] === nums[c] * nums[d]) count++;
                }
            }
        }
    }
    return count;
}
