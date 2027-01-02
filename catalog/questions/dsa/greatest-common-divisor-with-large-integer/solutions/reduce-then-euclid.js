function gcdQueries(a, b) {
    const answers = [];
    for (let i = 0; i < a.length; i++) {
        const x = a[i];
        let r = 0;
        for (const ch of b[i]) {
            const value = r * 10 + Number(ch);
            r = value % x;
        }
        // gcd(x, b) equals gcd(x, r), so Euclid runs on x and r.
        let p = x, q = r;
        while (q !== 0) {
            const t = p % q;
            p = q;
            q = t;
        }
        answers.push(p);
    }
    return answers;
}
