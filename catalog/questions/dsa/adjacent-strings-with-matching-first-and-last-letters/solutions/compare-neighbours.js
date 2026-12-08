function matchingEnds(words) {
    const result = [];
    for (let i = 0; i + 1 < words.length; i++) {
        const a = words[i];
        const b = words[i + 1];
        result.push(a[0] === b[0] && a[a.length - 1] === b[b.length - 1]);
    }
    return result;
}
