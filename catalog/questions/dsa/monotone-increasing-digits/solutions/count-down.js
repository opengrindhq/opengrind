function monotoneIncreasingDigits(n) {
    let x = n;
    while (true) {
        const digits = String(x);
        let drop = 1;  // walks to the first digit smaller than the one before it, or past the end
        while (drop < digits.length && digits[drop - 1] <= digits[drop]) {
            drop++;
        }
        if (drop === digits.length) {
            return x;
        }
        x--;
    }
}
