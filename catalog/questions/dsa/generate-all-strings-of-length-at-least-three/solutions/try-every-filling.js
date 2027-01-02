function allStrings(chars) {
    const result = [];
    let strings = [''];
    for (let size = 1; size <= chars.length; size++) {
        const grown = [];
        for (const string of strings) {
            for (const char of chars) {
                const longer = string + char;
                grown.push(longer);
                // A set drops repeats, so it is smaller when a character was used twice.
                if (size >= 3 && new Set(longer).size === size) result.push(longer);
            }
        }
        strings = grown;
    }
    return result;
}
