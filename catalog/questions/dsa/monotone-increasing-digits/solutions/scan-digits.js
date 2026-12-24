function monotoneIncreasingDigits(n) {
    const digits = String(n).split("");
    let i = 1;
    while (i < digits.length && digits[i - 1] <= digits[i]) {
        i++;
    }
    if (i < digits.length) {
        // Lower the digit before the first drop, stepping back over earlier digits that now drop too.
        while (i > 0 && digits[i - 1] > digits[i]) {
            digits[i - 1] = String(Number(digits[i - 1]) - 1);
            i--;
        }
        for (let j = i + 1; j < digits.length; j++) {
            digits[j] = "9";
        }
    }
    const answer = Number(digits.join(""));
    return answer;
}
