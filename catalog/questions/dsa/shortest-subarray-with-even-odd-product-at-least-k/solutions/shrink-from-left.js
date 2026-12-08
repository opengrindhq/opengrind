function shortestEvenOddProduct(nums, k) {
    let best = -1;
    let evens = 0, odds = 0;
    let right = 0;
    const n = nums.length;
    for (let left = 0; left < n; left++) {
        while (right < n && evens * odds < k) {
            if (nums[right] % 2 === 0) evens++; else odds++;
            right++;
        }
        if (evens * odds < k) break;
        if (best === -1 || right - left < best) best = right - left;
        if (nums[left] % 2 === 0) evens--; else odds--;
    }
    return best;
}
