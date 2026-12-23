function findLadders(beginWord, endWord, wordList) {
    const words = new Set(wordList);
    if (!words.has(endWord)) {
        return [];
    }
    const chains = [];
    const chain = [beginWord];
    const onChain = new Set([beginWord]);

    const extend = (word) => {
        if (word === endWord) {
            chains.push([...chain]);
            return;
        }
        for (let i = 0; i < word.length; i++) {
            for (const letter of "abcdefghijklmnopqrstuvwxyz") {
                const candidate = word.slice(0, i) + letter + word.slice(i + 1);
                if (words.has(candidate) && !onChain.has(candidate)) {
                    onChain.add(candidate);
                    chain.push(candidate);
                    extend(candidate);
                    chain.pop();
                    onChain.delete(candidate);
                }
            }
        }
    };

    extend(beginWord);
    let shortest = Infinity;
    for (const found of chains) {
        shortest = Math.min(shortest, found.length);
    }
    return chains.filter((found) => found.length === shortest);
}
