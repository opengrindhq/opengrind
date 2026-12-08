function smallestNumberWithDigitSum(n, k) {
    if (k < 1 || k > 9 * n) return "-1";
    const digits = new Array(n).fill(0);
    digits[0] = Math.max(1, k - 9 * (n - 1));
    let rem = k - digits[0];
    for (let i = n - 1; i > 0; i--) {
        const d = Math.min(9, rem);
        digits[i] = d;
        rem -= d;
    }
    return digits.join("");
}
