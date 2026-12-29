function minArrayLength(nums, k) {
    const n = nums.length;
    const best = Array.from({ length: n + 1 }, (_, i) => i);  // best[i]: the shortest length the first i numbers can reach
    let start = 0;  // where the last group of this best plan begins
    for (let i = 1; i <= n; i++) {
        let product = 1;
        for (let j = i - 1; j >= 0; j--) {
            // Past k the exact product doesn't matter, so cap it. A zero still turns it into 0.
            product = Math.min(product * nums[j], k + 1);
            const fits = product <= k || j === i - 1;  // a number alone needs no move
            if (fits && best[j] + 1 <= best[i]) {
                best[i] = best[j] + 1;
                start = j;
            }
        }
    }
    return best[n];
}
