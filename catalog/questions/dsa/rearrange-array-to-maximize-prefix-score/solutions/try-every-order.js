function maxScore(nums) {
    const order = new Array(nums.length).fill(0);
    const used = new Array(nums.length).fill(false);
    let best = 0;

    function countPositive() {
        const totals = [];
        let sum = 0;
        for (const x of order) {
            sum += x;
            totals.push(sum);
        }
        let score = 0;
        for (const total of totals) {
            if (total > 0) score++;
        }
        return score;
    }

    function place(spot) {
        if (spot === nums.length) {
            best = Math.max(best, countPositive());
            return;
        }
        for (let i = 0; i < nums.length; i++) {
            if (used[i]) continue;
            used[i] = true;
            order[spot] = nums[i];
            place(spot + 1);
            used[i] = false;
        }
    }

    place(0);
    return best;
}
