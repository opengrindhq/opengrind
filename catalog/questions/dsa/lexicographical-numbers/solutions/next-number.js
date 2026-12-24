function lexicalOrder(n) {
    const out = new Array(n);
    let current = 1;
    for (let i = 0; i < n; i++) {
        out[i] = current;
        const child = current * 10;
        if (child <= n) {
            current = child;
        } else {
            // Back up past trailing nines and past the end of n, then step to the next number.
            while (current % 10 === 9 || current >= n) current = Math.floor(current / 10);
            current++;
        }
    }
    return out;
}
