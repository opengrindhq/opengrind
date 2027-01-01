function digitSum(s, k) {
    while (s.length > k) {
        let joined = "";
        let rest = s;
        while (rest.length > 0) {
            const chunk = rest.slice(0, k);
            rest = rest.slice(k);
            let total = 0;
            for (const digit of chunk) {
                total += Number(digit);
            }
            joined += total;
        }
        s = joined;
    }
    return s;
}
