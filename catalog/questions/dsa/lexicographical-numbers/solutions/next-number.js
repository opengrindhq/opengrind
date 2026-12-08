function lexicalOrder(n) {
    const out = new Array(n);
    let current = 1;
    for (let i = 0; i < n; i++) {
        out[i] = current;
        if (current * 10 <= n) {
            current *= 10;
        } else {
            // Back up past trailing nines and past the end of n, then step to the next number.
            while (current % 10 === 9 || current >= n) current = Math.floor(current / 10);
            current++;
        }
    }
    return out;
}
