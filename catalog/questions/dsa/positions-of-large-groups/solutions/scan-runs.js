function largeGroupPositions(s) {
    const result = [];
    let start = 0;
    const n = s.length;
    for (let i = 0; i <= n; i++) {
        if (i === n || s[i] !== s[start]) {
            if (i - start >= 3) {
                result.push([start, i - 1]);
            }
            start = i;
        }
    }
    return result;
}
