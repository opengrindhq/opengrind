function encryptNumber(n) {
    let value = 1;
    for (let i = n; i >= 1; i--) {
        const place = (n - i) % 4;
        if (place === 0) value *= i;
        else if (place === 1) value = Math.floor(value / i);
        else if (place === 2) value += i;
        else value -= i;
    }
    return value;
}
