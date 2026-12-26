function longestCommonPrefix(arr1, arr2) {
    // Store the prefixes of each arr1 number, longest first.
    const prefixes = new Set();
    for (const x of arr1) {
        for (let prefix = x; prefix > 0; prefix = Math.floor(prefix / 10)) prefixes.add(prefix);
    }

    // Look up the prefixes of each arr2 number, longest first, while they can still beat best.
    let best = 0;
    for (const y of arr2) {
        const digits = String(y).length;
        let prefix = y;
        for (let length = digits; length > best; length--) {
            if (prefixes.has(prefix)) {
                best = length;
                break;
            }
            prefix = Math.floor(prefix / 10);
        }
    }
    return best;
}
