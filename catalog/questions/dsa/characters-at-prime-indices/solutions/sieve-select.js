function primeIndexChars(text) {
    const n = text.length;
    const isPrime = new Array(n).fill(false);
    for (let i = 2; i < n; i++) isPrime[i] = true;
    for (let i = 2; i < n; i++) {
        if (isPrime[i]) {
            // A multiple between i and i * i has a smaller prime factor, so it is already struck out.
            const square = i * i;
            for (let j = square; j < n; j += i) isPrime[j] = false;
        }
    }
    let out = "";
    for (let i = 0; i < n; i++) {
        if (isPrime[i]) out += text[i];
    }
    return out;
}
