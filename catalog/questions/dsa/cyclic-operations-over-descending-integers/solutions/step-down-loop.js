function encryptNumber(n) {
    let value = 1;
    for (let i = n; i >= 1; i--) {
        const step = (n - i) % 4;
        if (step === 0) value *= i;
        else if (step === 1) value = Math.floor(value / i);
        else if (step === 2) value += i;
        else value -= i;
    }
    return value;
}
