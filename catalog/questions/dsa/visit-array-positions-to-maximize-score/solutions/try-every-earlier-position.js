function maxScore(nums, x) {
    // best[j] is the highest score of a walk that ends at position j.
    const best = [nums[0]];
    let answer = nums[0];
    for (let j = 1; j < nums.length; j++) {
        let before = -Infinity;
        for (let i = 0; i < j; i++) {
            // The score position i arrives with, after losing x if the parity changes.
            const arrive = best[i] - (nums[i] % 2 !== nums[j] % 2 ? x : 0);
            before = Math.max(before, arrive);
        }
        const here = before + nums[j];
        best.push(here);
        answer = Math.max(answer, here);
    }
    return answer;
}
