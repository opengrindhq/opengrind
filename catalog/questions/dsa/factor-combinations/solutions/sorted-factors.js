function getFactors(n) {
    const result = [];
    const walk = (left, smallest, path) => {
        for (let f = smallest; f * f <= left; f++) {
            if (left % f !== 0) continue;
            result.push([...path, f, left / f]);
            walk(left / f, f, [...path, f]);
        }
    };
    walk(n, 2, []);
    return result;
}
