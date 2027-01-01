function primeIndexChars(text) {
    const n = text.length;
    let out = "";
    for (let i = 2; i < n; i++) {
        let d = 2;
        while (d * d <= i && i % d !== 0) d++;
        // The loop passed the square root of i without finding a divisor.
        const prime = d * d > i;
        if (prime) out += text[i];
    }
    return out;
}
