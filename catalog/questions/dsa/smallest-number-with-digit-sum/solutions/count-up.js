function smallestNumberWithDigitSum(n, k) {
    const digits = new Array(n).fill(0);
    digits[0] = 1;
    while (true) {
        const number = digits.join("");
        let total = 0;
        for (const d of digits) total += d;
        if (total === k) return number;
        // Add one: 9s at the end turn to 0, and the digit before them goes up.
        let i = n - 1;
        while (i >= 0 && digits[i] === 9) {
            digits[i] = 0;
            i--;
        }
        if (i < 0) return "-1";
        digits[i]++;
    }
}
