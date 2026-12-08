function shortestUniquePrefix(words) {
    const n = words.length;
    const order = [...Array(n).keys()].sort((a, b) => (words[a] < words[b] ? -1 : words[a] > words[b] ? 1 : 0));
    const result = new Array(n);
    for (let pos = 0; pos < n; pos++) {
        const i = order[pos];
        let shared = 0;
        if (pos > 0) shared = Math.max(shared, sharedLength(words[order[pos - 1]], words[i]));
        if (pos + 1 < n) shared = Math.max(shared, sharedLength(words[i], words[order[pos + 1]]));
        result[i] = words[i].slice(0, shared + 1);
    }
    return result;
}

function sharedLength(a, b) {
    let k = 0;
    while (k < a.length && k < b.length && a[k] === b[k]) k++;
    return k;
}
