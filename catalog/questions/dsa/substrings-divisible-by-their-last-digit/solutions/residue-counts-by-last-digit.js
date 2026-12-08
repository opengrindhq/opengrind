function countSubstrings(s) {
    const digits = Array.from(s, (ch) => ch.charCodeAt(0) - 48);
    const seen3 = [1, 0, 0];
    const seen9 = [1, 0, 0, 0, 0, 0, 0, 0, 0];
    const seen7 = [1, 0, 0, 0, 0, 0, 0];
    let total = 0;
    let sum9 = 0, weighted7 = 0, power5 = 1;
    for (let i = 0; i < digits.length; i++) {
        const d = digits[i];
        sum9 = (sum9 + d) % 9;
        weighted7 = (weighted7 + d * power5) % 7;
        power5 = (power5 * 5) % 7;
        if (d !== 0) {
            if (d === 1 || d === 2 || d === 5) {
                total += i + 1;
            } else if (d === 3 || d === 6) {
                total += seen3[sum9 % 3];
            } else if (d === 9) {
                total += seen9[sum9];
            } else if (d === 7) {
                total += seen7[weighted7];
            } else if (d === 4) {
                total += 1;
                if (i >= 1 && (10 * digits[i - 1] + d) % 4 === 0) total += i;
            } else {
                total += 1;
                if (i >= 1 && (10 * digits[i - 1] + d) % 8 === 0) total += 1;
                if (i >= 2 && (100 * digits[i - 2] + 10 * digits[i - 1] + d) % 8 === 0) total += i - 1;
            }
        }
        seen3[sum9 % 3]++;
        seen9[sum9]++;
        seen7[weighted7]++;
    }
    return total;
}
