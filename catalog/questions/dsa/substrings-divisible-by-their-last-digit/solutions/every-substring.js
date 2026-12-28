function countSubstrings(s) {
    const digits = Array.from(s, (ch) => ch.charCodeAt(0) - 48);
    let total = 0;
    for (let end = 0; end < digits.length; end++) {
        const d = digits[end];
        const remainders = []; // one for every substring that ends here, the shortest first
        if (d !== 0) {
            let remainder = 0;
            let place = 1; // what the digit at start is worth: 1, 10, 100, ... modulo d
            for (let start = end; start >= 0; start--) {
                remainder = (remainder + digits[start] * place) % d;
                place = (place * 10) % d;
                remainders.push(remainder);
            }
        }
        const starts = remainders.filter((r) => r === 0).length;
        total += starts;
    }
    return total;
}
