function smallestNumberWithDigitSum(n, k) {
    if (k < 1 || k > 9 * n) return "-1";
    const digits = new Array(n).fill(0);
    const most = 9 * (n - 1); // the most the digits after the first can add
    const first = Math.max(1, k - most);
    digits[0] = first;
    let rem = k - first;
    for (let i = n - 1; i > 0; i--) {
        const d = Math.min(9, rem);
        digits[i] = d;
        rem -= d;
    }
    return digits.join("");
}
