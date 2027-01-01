function digitSum(s, k) {
    while (s.length > k) {
        let joined = "";
        for (let start = 0; start < s.length; start += k) {
            const chunk = s.slice(start, start + k);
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
