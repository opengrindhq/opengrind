function countLongestIncreasing(nums) {
    const n = nums.length;
    let best = 0;
    let count = 0;
    for (let mask = 1; mask < 2 ** n; mask++) {
        // Division, not a shift: a shift only sees 32 bits.
        const picked = nums.filter((_, i) => Math.floor(mask / 2 ** i) % 2 === 1);
        const rising = picked.every((x, i) => i === 0 || picked[i - 1] < x);
        if (!rising) continue;
        if (picked.length > best) {
            best = picked.length;
            count = 1;
        } else if (picked.length === best) {
            count++;
        }
    }
    return count;
}
