function shortestEvenOddProduct(nums, k) {
    const n = nums.length;
    let best = -1;
    for (let start = 0; start < n; start++) {
        let evens = 0;
        let odds = 0;
        for (let end = start; end < n; end++) {
            if (nums[end] % 2 === 0) {
                evens++;
            } else {
                odds++;
            }
            const score = evens * odds;
            if (score >= k) {
                const length = end - start + 1;
                if (best === -1 || length < best) {
                    best = length;
                }
                break;
            }
        }
    }
    return best;
}
