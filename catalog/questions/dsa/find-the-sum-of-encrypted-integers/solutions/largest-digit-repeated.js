function sumOfEncryptedInt(nums) {
    let total = 0;
    for (const x of nums) {
        let largest = 0;
        let ones = 0;
        let rest = x;
        while (rest > 0) {
            const digit = rest % 10;
            rest = Math.floor(rest / 10);
            largest = Math.max(largest, digit);
            ones = ones * 10 + 1;
        }
        const encrypted = largest * ones;
        total += encrypted;
    }
    return total;
}
