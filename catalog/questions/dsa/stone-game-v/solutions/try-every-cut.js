/**
 * @param {number[]} stoneValue
 * @return {number}
 */
function stoneGameV(stoneValue) {
    const n = stoneValue.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + stoneValue[i];
    const memo = Array.from({ length: n }, () => new Array(n).fill(-1));

    // The most Alice can still score when stones l to r are left.
    function solve(l, r) {
        if (l === r) return 0;
        if (memo[l][r] === -1) {
            let most = 0;
            for (let k = l; k < r; k++) {
                // Cut after stone k.
                const left = prefix[k + 1] - prefix[l];
                const right = prefix[r + 1] - prefix[k + 1];
                const leftLater = solve(l, k);
                const rightLater = solve(k + 1, r);
                let option;
                if (left < right) {
                    option = left + leftLater;
                } else if (left > right) {
                    option = right + rightLater;
                } else {
                    option = Math.max(left + leftLater, right + rightLater);
                }
                most = Math.max(most, option);
            }
            memo[l][r] = most;
        }
        return memo[l][r];
    }

    return solve(0, n - 1);
}
