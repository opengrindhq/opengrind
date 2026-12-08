function numberBrackets(s) {
    const out = [];
    const openNumbers = [];
    let nextNumber = 1;
    for (const ch of s) {
        if (ch === '(') {
            out.push(nextNumber);
            openNumbers.push(nextNumber);
            nextNumber++;
        } else {
            out.push(openNumbers.pop());
        }
    }
    return out;
}
