function addToArrayForm(num, k) {
    const digits = [];
    let carry = k;
    for (let i = num.length - 1; i >= 0; i--) {
        carry += num[i];
        digits.push(carry % 10);
        carry = Math.floor(carry / 10);
    }
    while (carry > 0) {
        digits.push(carry % 10);
        carry = Math.floor(carry / 10);
    }
    return digits.reverse();
}
