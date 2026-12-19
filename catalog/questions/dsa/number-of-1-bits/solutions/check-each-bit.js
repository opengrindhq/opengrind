function hammingWeight(n) {
    let count = 0;
    for (let position = 0; position < 31; position++) {
        count += (n >> position) & 1;
    }
    return count;
}
