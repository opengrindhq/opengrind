function remainder(digits, d) {
    let r = 0;
    for (const ch of digits) {
        const value = r * 10 + Number(ch);
        r = value % d;
    }
    return r;
}

function gcdQueries(a, b) {
    const answers = [];
    for (let i = 0; i < a.length; i++) {
        const x = a[i];
        let answer = 1;
        // The first number that divides both is the largest, since d counts down.
        for (let d = x; d > 0; d--) {
            const over = x % d;
            if (over !== 0) continue;
            const left = remainder(b[i], d);
            if (left === 0) {
                answer = d;
                break;
            }
        }
        answers.push(answer);
    }
    return answers;
}
