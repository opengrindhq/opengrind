function plusOne(digits) {
    const number = BigInt(digits.join("")) + 1n;
    return Array.from(String(number), Number);
}
