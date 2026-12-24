function lexicalOrder(n) {
    const texts = [];
    for (let number = 1; number <= n; number++) texts.push(String(number));
    // With no comparison function, sort compares strings character by character.
    texts.sort();
    return texts.map(Number);
}
