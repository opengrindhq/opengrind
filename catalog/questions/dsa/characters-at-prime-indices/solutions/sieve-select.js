function primeIndexChars(text) {
    const n = text.length;
    const isPrime = new Array(n).fill(false);
    for (let i = 2; i < n; i++) isPrime[i] = true;
    for (let i = 2; i < n; i++) {
        if (isPrime[i]) {
            for (let j = i * i; j < n; j += i) isPrime[j] = false;
        }
    }
    let out = "";
    for (let i = 0; i < n; i++) {
        if (isPrime[i]) out += text[i];
    }
    return out;
}
