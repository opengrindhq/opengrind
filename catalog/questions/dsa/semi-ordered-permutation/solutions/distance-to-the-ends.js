function semiOrderedPermutation(nums) {
    const n = nums.length;
    const oneAt = nums.indexOf(1);
    const lastAt = nums.indexOf(n);
    let moves = oneAt + (n - 1 - lastAt);
    if (oneAt > lastAt) moves--;
    return moves;
}
