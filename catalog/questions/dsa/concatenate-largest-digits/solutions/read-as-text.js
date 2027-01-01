function concatenateLargestDigits(a, b, c) {
    const texts = [String(a), String(b), String(c)];
    let answer = "";
    for (const text of texts) {
        let best = 0;
        for (let i = 1; i < text.length; i++) {
            if (text[i] > text[best]) best = i;
        }
        answer += text[best];
    }
    return Number(answer);
}
