function getFactors(n) {
    const found = new Map();
    const path = [];
    const walk = (left) => {
        for (let f = 2; f < left; f++) {
            if (left % f !== 0) continue;
            const rest = left / f;
            // Every order of one combination sorts the same way, so its text keeps it once.
            const combo = [...path, f, rest].sort((a, b) => a - b);
            found.set(combo.join(","), combo);
            path.push(f);
            walk(rest);
            path.pop();
        }
    };
    walk(n);
    return [...found.values()];
}
