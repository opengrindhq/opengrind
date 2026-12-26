function generateBinaryNumbers(n) {
    const result = [];
    for (let i = 1; i <= n; i++) {
        result.push(i.toString(2));
    }
    return result;
}
