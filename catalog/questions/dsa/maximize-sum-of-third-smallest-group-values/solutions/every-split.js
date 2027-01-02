function maxThirdSum(nums) {
    const n = nums.length;
    if (n < 3) return -1;

    // Third-smallest value of nums[from..end-1].
    const thirdSmallest = (from, end) =>
        nums.slice(from, end).sort((x, y) => x - y)[2];

    // Highest total for the first `end` values.
    function best(end) {
        const whole = thirdSmallest(0, end);  // keep them all in one piece
        let total = whole;
        for (let cut = 3; cut <= end - 3; cut++) {
            const score = thirdSmallest(cut, end);  // the last piece, after the cut
            const before = best(cut);
            const offer = before + score;
            total = Math.max(total, offer);
        }
        return total;
    }

    return best(n);
}
