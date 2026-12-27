function containsValue(values, k) {
    const at = (i) => (values[i] === undefined ? null : values[i]);
    let i = 0;
    let value;
    while (true) {
        value = at(i);
        if (value === null || value >= k) break;
        i += 1;
    }
    return value === k ? 1 : 0;
}
