function reverseStrings(strings) {
    const result = [];
    for (const s of strings) {
        const built = [];
        for (const ch of s) built.unshift(ch);
        result.push(built.join(""));
    }
    return result;
}
