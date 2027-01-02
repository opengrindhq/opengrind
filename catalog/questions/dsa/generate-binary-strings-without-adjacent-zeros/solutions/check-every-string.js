function validStrings(n) {
    const result = [];
    for (let number = 0; number < (1 << n); number++) {
        const text = number.toString(2).padStart(n, '0');
        // The place of the first two zeros side by side, or -1.
        const pair = text.indexOf('00');
        if (pair === -1) result.push(text);
    }
    return result;
}
