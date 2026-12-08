function gcdQueries(a, b) {
    const answers = [];
    for (let i = 0; i < a.length; i++) {
        const x = a[i];
        let r = 0;
        for (const ch of b[i]) {
            r = (r * 10 + Number(ch)) % x;
        }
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
