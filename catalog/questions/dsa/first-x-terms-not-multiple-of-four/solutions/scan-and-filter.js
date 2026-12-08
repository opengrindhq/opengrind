function firstTerms(x) {
    const result = [];
    for (let n = 0; result.length < x; n++) {
        const value = 3 * n + 2;
        if (value % 4 !== 0) result.push(value);
    }
    return result;
}
