function grayCode(n) {
    const seq = [];
    for (let i = 0; i < 1 << n; i++) {
        const half = i >> 1;
        const value = i ^ half;
        seq.push(value);
    }
    return seq;
}
