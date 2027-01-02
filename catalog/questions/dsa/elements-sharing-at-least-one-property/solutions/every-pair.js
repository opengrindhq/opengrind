function sharedPropertyIds(elements) {
    const n = elements.length;
    const found = new Array(n).fill(false);
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const a = elements[i];
            const b = elements[j];
            for (let p = 1; p <= 3; p++) {
                if (a[p] === b[p]) {
                    found[i] = true;
                    found[j] = true;
                    break;
                }
            }
        }
    }
    const result = [];
    for (let i = 0; i < n; i++) {
        if (found[i]) result.push(elements[i][0]);
    }
    return result.sort((a, b) => a - b);
}
