function sumOfEncryptedInt(nums) {
    let total = 0;
    for (const x of nums) {
        const digits = String(x);
        let largest = "0";
        for (const c of digits) {
            if (c > largest) {
                largest = c;
            }
        }
        let encrypted = "";
        for (const c of digits) {
            encrypted += largest;
        }
        total += Number(encrypted);
    }
    return total;
}
