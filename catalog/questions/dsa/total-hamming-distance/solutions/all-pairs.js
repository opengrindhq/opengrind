function totalHammingDistance(nums) {
    let total = 0;
    for (let i = 0; i < nums.length; i++) {
        for (let j = i + 1; j < nums.length; j++) {
            const diff = nums[i] ^ nums[j];  // a 1 in every place where the two numbers differ
            let distance = 0;
            for (let rest = diff; rest > 0; rest >>= 1) {
                distance += rest & 1;
            }
            total += distance;
        }
    }
    return total;
}
