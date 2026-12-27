function shortestUniquePrefix(words) {
    const n = words.length;
    const order = [...Array(n).keys()].sort((a, b) => (words[a] < words[b] ? -1 : words[a] > words[b] ? 1 : 0));
    const ordered = order.map((i) => words[i]);
    const result = new Array(n);
    for (let pos = 0; pos < n; pos++) {
        const word = ordered[pos];
        const before = pos > 0 ? sharedLength(ordered[pos - 1], word) : 0;
        const after = pos + 1 < n ? sharedLength(word, ordered[pos + 1]) : 0;
        const longest = Math.max(before, after);
        const i = order[pos];
        result[i] = word.slice(0, longest + 1);
    }
    return result;
}

function sharedLength(a, b) {
    let length = 0;
    while (length < a.length && length < b.length && a[length] === b[length]) length++;
    return length;
}
