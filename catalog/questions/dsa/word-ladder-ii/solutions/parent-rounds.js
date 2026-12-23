function findLadders(beginWord, endWord, wordList) {
    const words = new Set(wordList);
    if (!words.has(endWord)) {
        return [];
    }
    const parents = new Map();
    const seen = new Set([beginWord]);
    let level = [beginWord];
    while (level.length > 0 && !parents.has(endWord)) {
        const found = new Map();
        for (const word of level) {
            const reached = [];
            for (let i = 0; i < word.length; i++) {
                for (const letter of "abcdefghijklmnopqrstuvwxyz") {
                    const candidate = word.slice(0, i) + letter + word.slice(i + 1);
                    if (words.has(candidate) && !seen.has(candidate)) {
                        reached.push(candidate);
                        if (!found.has(candidate)) {
                            found.set(candidate, []);
                        }
                        found.get(candidate).push(word);
                    }
                }
            }
        }
        level = [...found.keys()];
        for (const [word, sources] of found) {
            seen.add(word);
            parents.set(word, sources);
        }
    }
    const result = [];
    if (!parents.has(endWord)) {
        return result;
    }
    const collect = (word, tail) => {
        if (word === beginWord) {
            result.push([beginWord, ...tail]);
            return;
        }
        for (const parent of parents.get(word)) {
            collect(parent, [word, ...tail]);
        }
    };
    collect(endWord, []);
    return result;
}
