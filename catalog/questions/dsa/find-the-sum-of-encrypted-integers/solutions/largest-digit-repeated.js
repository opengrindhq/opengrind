function sumOfEncryptedInt(nums) {
    let total = 0;
    for (const x of nums) {
        const digits = String(x);
        let largest = 0;
        for (const c of digits) {
            largest = Math.max(largest, Number(c));
        }
        const ones = Number("1".repeat(digits.length));
        total += largest * ones;
    }
    return total;
}
