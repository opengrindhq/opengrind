function maxScore(nums, x) {
    const NEG = -1e15;
    const best = [NEG, NEG];  // best[p] is the highest score of a walk ending on parity p
    best[nums[0] % 2] = nums[0];
    let answer = nums[0];
    for (let j = 1; j < nums.length; j++) {
        const p = nums[j] % 2;
        // Come from the same parity for free, or from the other parity and pay x.
        const here = nums[j] + Math.max(best[p], best[1 - p] - x);
        best[p] = Math.max(best[p], here);
        answer = Math.max(answer, here);
    }
    return answer;
}
