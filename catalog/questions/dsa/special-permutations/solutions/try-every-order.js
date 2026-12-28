/**
 * @param {number[]} nums
 * @return {number}
 */
function specialPerm(nums) {
    const MOD = 1000000007;
    const n = nums.length;
    const order = new Array(n);
    const placed = new Array(n).fill(false);
    let total = 0;

    function isSpecial() {
        for (let at = 0; at + 1 < n; at++) {
            const a = order[at], b = order[at + 1];
            if (a % b !== 0 && b % a !== 0) return false;
        }
        return true;
    }

    // The first `count` places of the order are filled. Try each number not placed yet in the next one.
    function place(count) {
        if (count === n) {
            const special = isSpecial();
            if (special) total++;
            return;
        }
        for (let i = 0; i < n; i++) {
            if (placed[i]) continue;
            placed[i] = true;
            order[count] = nums[i];
            place(count + 1);
            placed[i] = false;
        }
    }

    place(0);
    return total % MOD;
}
