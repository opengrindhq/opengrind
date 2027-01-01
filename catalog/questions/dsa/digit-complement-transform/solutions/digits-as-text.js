function digitComplement(n) {
    const text = String(n);
    const newDigits = [];
    for (const ch of text) {
        const digit = Number(ch);
        const mapped = 9 - digit;
        newDigits.push(String(mapped));
    }
    return Number(newDigits.join(""));
}
