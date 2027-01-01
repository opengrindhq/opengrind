function semiOrderedPermutation(nums) {
    const n = nums.length;
    let oneAt = 0, lastAt = 0;
    for (let i = 0; i < n; i++) {
        if (nums[i] === 1) oneAt = i;
        if (nums[i] === n) lastAt = i;
    }
    const toFront = oneAt;  // the entries before the 1
    const toBack = n - 1 - lastAt;  // the entries after the largest value
    let moves = toFront + toBack;
    // The 1 passes the largest value on its way left, and that swap moves both.
    if (oneAt > lastAt) moves--;
    return moves;
}
