function add(a, b) {
    return Number(a) + Number(b);
}

function minimumSum(num) {
    const digits = String(num).split('').sort();
    // The two smallest digits take the tens places and the two largest take the units places.
    const tens = add(digits[0], digits[1]);
    const units = add(digits[2], digits[3]);
    const total = tens * 10 + units;
    return total;
}
