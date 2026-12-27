function splitCircular(values) {
    const half = Math.floor(values.length / 2);
    const first = [];
    const second = [];
    for (let i = 0; i < values.length; i++) {
        const value = values[i];
        if (i < half) {
            first.push(value);
        } else {
            second.push(value);
        }
    }
    return [first, second];
}
