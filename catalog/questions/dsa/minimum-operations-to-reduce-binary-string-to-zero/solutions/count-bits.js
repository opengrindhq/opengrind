function minOperations(s) {
    const first = s.indexOf('1'); // the digits before it are leading zeros
    if (first === -1) return 0;
    let ones = 0;
    let halvings = 0;
    for (let i = first; i < s.length; i++) {
        const digit = s[i];
        if (digit === '1') ones++; // cleared by one subtraction
        halvings = i - first; // every digit after the first 1 is halved away
    }
    return ones + halvings;
}
