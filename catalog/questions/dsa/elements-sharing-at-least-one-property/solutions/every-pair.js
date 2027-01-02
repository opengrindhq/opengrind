function sharedPropertyIds(elements) {
    const n = elements.length;
    const found = new Array(n).fill(false);
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            for (let p = 0; p < 3; p++) {
                const mine = elements[i][p + 1];
                const theirs = elements[j][p + 1];
                if (mine === theirs) {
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
