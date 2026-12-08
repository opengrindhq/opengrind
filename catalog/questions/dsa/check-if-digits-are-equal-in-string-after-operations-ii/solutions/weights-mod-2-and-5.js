function hasSameDigits(s) {
    const m = s.length - 2;
    const pascal5 = [[1, 0, 0, 0, 0], [1, 1, 0, 0, 0], [1, 2, 1, 0, 0], [1, 3, 3, 1, 0], [1, 4, 1, 4, 1]];
    let first2 = 0, second2 = 0, first5 = 0, second5 = 0;
    for (let i = 0; i <= m; i++) {
        const x = s.charCodeAt(i) - 48, y = s.charCodeAt(i + 1) - 48;
        if ((i & m) === i) {
            first2 += x;
            second2 += y;
        }
        let w = 1, a = m, b = i;
        while (b > 0) {
            if (b % 5 > a % 5) {
                w = 0;
                break;
            }
            w = (w * pascal5[a % 5][b % 5]) % 5;
            a = Math.floor(a / 5);
            b = Math.floor(b / 5);
        }
        first5 += w * x;
        second5 += w * y;
    }
    return first2 % 2 === second2 % 2 && first5 % 5 === second5 % 5;
}
