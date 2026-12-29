function countUniqueXorTriplets(nums) {
    const n = nums.length;
    const results = new Array(2048).fill(false);  // values up to 1500 fit in 11 bits, so every XOR is below 2048
    for (let i = 0; i < n; i++)
        for (let j = i; j < n; j++) {  // j starts at i, so positions may repeat
            const pair = nums[i] ^ nums[j];
            for (let k = j; k < n; k++) {
                const value = pair ^ nums[k];
                results[value] = true;
            }
        }
    return results.filter(Boolean).length;
}
