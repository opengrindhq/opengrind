/**
 * @param {number[]} nums
 * @return {number}
 */
function maxSum(nums) {
    const biggest = new Array(10).fill(0);  // biggest number seen so far for each largest digit; 0 means none yet
    let best = -1;
    for (const x of nums) {
        let digit = 0;
        for (let rest = x; rest > 0; rest = Math.floor(rest / 10)) {
            digit = Math.max(digit, rest % 10);
        }
        const partner = biggest[digit];
        if (partner > 0) {
            const total = partner + x;
            best = Math.max(best, total);
        }
        biggest[digit] = Math.max(partner, x);
    }
    return best;
}
