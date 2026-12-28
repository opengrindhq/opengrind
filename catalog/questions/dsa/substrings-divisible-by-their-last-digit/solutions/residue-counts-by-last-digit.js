function countSubstrings(s) {
    const digits = Array.from(s, (ch) => ch.charCodeAt(0) - 48);
    // How many earlier prefixes left each remainder by 3, by 9 and by 7. The empty prefix leaves 0.
    const seen3 = [1, 0, 0];
    const seen9 = [1, 0, 0, 0, 0, 0, 0, 0, 0];
    const seen7 = [1, 0, 0, 0, 0, 0, 0];
    let sum9 = 0; // digit sum so far, modulo 9
    let weighted7 = 0; // sum of digit * weight so far, modulo 7
    let power5 = 1; // the next digit's weight: 1, 5, 25, ... modulo 7, since 5 undoes a 10 there
    let total = 0;
    for (let i = 0; i < digits.length; i++) {
        const d = digits[i];
        sum9 = (sum9 + d) % 9;
        const sum3 = sum9 % 3;
        const part = d * power5;
        weighted7 = (weighted7 + part) % 7;
        power5 = (power5 * 5) % 7;
        let starts = 0; // how many substrings that end here count
        if (d === 1 || d === 2 || d === 5) {
            starts = i + 1;
        } else if (d === 3 || d === 6) {
            starts = seen3[sum3];
        } else if (d === 9) {
            starts = seen9[sum9];
        } else if (d === 7) {
            starts = seen7[weighted7];
        } else if (d === 4) {
            starts = 1;
            if (i >= 1) {
                const last2 = 10 * digits[i - 1] + d;
                if (last2 % 4 === 0) starts += i;
            }
        } else if (d === 8) {
            starts = 1;
            if (i >= 1) {
                const last2 = 10 * digits[i - 1] + d;
                if (last2 % 8 === 0) starts += 1;
                if (i >= 2) {
                    const last3 = 100 * digits[i - 2] + last2;
                    if (last3 % 8 === 0) starts += i - 1;
                }
            }
        }
        total += starts;
        seen3[sum3]++;
        seen9[sum9]++;
        seen7[weighted7]++;
    }
    return total;
}
