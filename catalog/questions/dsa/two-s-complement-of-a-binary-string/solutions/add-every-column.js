function twosComplement(s) {
    let out = '';
    let carry = 1;  // the one to add
    for (let i = s.length - 1; i >= 0; i--) {
        const flipped = s[i] === '0' ? 1 : 0;
        const total = flipped + carry;
        const digit = total % 2;
        carry = Math.floor(total / 2);
        out = digit + out;
    }
    return out;
}
