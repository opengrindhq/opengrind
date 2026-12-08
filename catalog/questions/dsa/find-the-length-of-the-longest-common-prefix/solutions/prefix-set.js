function longestCommonPrefix(arr1, arr2) {
    // Every prefix of every number in arr1.
    const prefixes = new Set();
    for (const x of arr1) {
        for (let v = x; v > 0; v = Math.floor(v / 10)) prefixes.add(v);
    }

    let best = 0;
    for (const y of arr2) {
        const digits = String(y).length;
        let v = y;
        for (let length = digits; length > best; length--) {
            if (prefixes.has(v)) {
                best = length;
                break;
            }
            v = Math.floor(v / 10);
        }
    }
    return best;
}
