function splitCircular(values) {
    const half = Math.floor(values.length / 2);
    return [values.slice(0, half), values.slice(half)];
}
