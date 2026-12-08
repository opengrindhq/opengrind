function digitSum(s, k) {
    while (s.length > k) {
        let next = "";
        for (let start = 0; start < s.length; start += k) {
            const end = Math.min(s.length, start + k);
            let total = 0;
            for (let i = start; i < end; i++) {
                total += s.charCodeAt(i) - 48;
            }
            next += total;
        }
        s = next;
    }
    return s;
}
