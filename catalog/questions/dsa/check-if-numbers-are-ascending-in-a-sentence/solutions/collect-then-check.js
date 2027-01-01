function areNumbersAscending(s) {
    const tokens = s.split(" ");
    const numbers = [];
    for (const token of tokens) {
        if (token[0] >= "0" && token[0] <= "9") {
            numbers.push(Number(token));
        }
    }
    for (let i = 1; i < numbers.length; i++) {
        const value = numbers[i];
        const before = numbers[i - 1];
        if (value <= before) return false;
    }
    return true;
}
