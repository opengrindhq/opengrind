function shortestEvenOddProduct(nums, k) {
    const n = nums.length;
    let best = -1;
    let evens = 0;
    let odds = 0;
    let right = 0;
    let score = 0;
    for (let left = 0; left < n; left++) {
        while (right < n && score < k) {
            const value = nums[right];
            if (value % 2 === 0) {
                evens++;
            } else {
                odds++;
            }
            right++;
            score = evens * odds;
        }
        if (score < k) {
            break;
        }
        const length = right - left;
        if (best === -1 || length < best) {
            best = length;
        }
        const dropped = nums[left];
        if (dropped % 2 === 0) {
            evens--;
        } else {
            odds--;
        }
        score = evens * odds;
    }
    return best;
}
