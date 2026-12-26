function countSmallerOrEqual(a, b) {
    const result = [];
    for (const x of a) {
        let count = 0;
        for (const value of b) {
            if (value <= x) {
                count++;
            }
        }
        result.push(count);
    }
    return result;
}
