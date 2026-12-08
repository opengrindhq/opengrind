function synonymousSentences(pairs, sentence) {
    const syn = new Map();
    for (let i = 0; i + 1 < pairs.length; i += 2) {
        if (!syn.has(pairs[i])) syn.set(pairs[i], new Set());
        if (!syn.has(pairs[i + 1])) syn.set(pairs[i + 1], new Set());
        syn.get(pairs[i]).add(pairs[i + 1]);
        syn.get(pairs[i + 1]).add(pairs[i]);
    }
    let partial = [''];
    for (const w of sentence) {
        const options = new Set([w, ...(syn.get(w) || [])]);
        const next = [];
        for (const prefix of partial)
            for (const opt of options)
                next.push(prefix === '' ? opt : prefix + ' ' + opt);
        partial = next;
    }
    return [...new Set(partial)].sort();
}
