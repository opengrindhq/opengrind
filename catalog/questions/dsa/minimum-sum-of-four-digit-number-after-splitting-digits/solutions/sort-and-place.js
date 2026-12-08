function minimumSum(num) {
    const digits = String(num).split('').sort();
    // The two smallest digits take the tens places and the two largest take the units places.
    const tens = Number(digits[0]) + Number(digits[1]);
    const units = Number(digits[2]) + Number(digits[3]);
    return tens * 10 + units;
}
