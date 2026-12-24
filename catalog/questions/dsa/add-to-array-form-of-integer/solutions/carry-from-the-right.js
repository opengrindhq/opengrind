function addToArrayForm(num, k) {
    const written = []; // digits of the answer, ones first
    let carry = k;
    for (let i = num.length - 1; i >= 0; i--) {
        const digit = num[i];
        const total = carry + digit;
        written.push(total % 10);
        carry = Math.floor(total / 10);
    }
    while (carry > 0) {
        const total = carry; // num has no digit here
        written.push(total % 10);
        carry = Math.floor(total / 10);
    }
    return written.reverse();
}
