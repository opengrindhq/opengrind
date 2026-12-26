function longestNiceSubarray(nums) {
    let best = 0, left = 0;
    let used = 0;  // every bit that some value in the window has
    for (let right = 0; right < nums.length; right++) {
        const x = nums[right];
        let clash = used & x;
        while (clash !== 0) {
            used ^= nums[left];  // the window's values share no bits, so only the leftmost value's bits go
            left++;
            clash = used & x;
        }
        used |= x;
        const length = right - left + 1;
        best = Math.max(best, length);
    }
    return best;
}
