function plusOne(digits) {
    const result = digits.slice();
    for (let i = result.length - 1; i >= 0; i--) {
        const digit = result[i];
        const total = digit + 1;
        if (digit < 9) {
            result[i] = total;
            return result;
        }
        result[i] = 0; // total is 10: write 0 and add one to the digit on the left
    }
    result.unshift(1); // every digit was 9
    return result;
}
