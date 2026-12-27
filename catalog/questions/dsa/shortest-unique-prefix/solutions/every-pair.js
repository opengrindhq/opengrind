function shortestUniquePrefix(words) {
    const n = words.length;
    const result = [];
    for (let i = 0; i < n; i++) {
        const word = words[i];
        const shared = new Array(n).fill(0);
        for (let j = 0; j < n; j++) {
            if (j !== i) shared[j] = sharedLength(word, words[j]);
        }
        const longest = Math.max(...shared);
        result.push(word.slice(0, longest + 1));
    }
    return result;
}

function sharedLength(a, b) {
    let length = 0;
    while (length < a.length && length < b.length && a[length] === b[length]) length++;
    return length;
}
