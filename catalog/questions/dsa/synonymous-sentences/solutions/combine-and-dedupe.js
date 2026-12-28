function synonymousSentences(pairs, sentence) {
    const syn = new Map();
    for (let i = 0; i + 1 < pairs.length; i += 2) {
        const a = pairs[i], b = pairs[i + 1];
        if (!syn.has(a)) syn.set(a, new Set());
        if (!syn.has(b)) syn.set(b, new Set());
        syn.get(a).add(b);
        syn.get(b).add(a);
    }

    let partial = [''];
    for (const w of sentence) {
        // A set, so a repeated pair doesn't multiply the work.
        const options = new Set([w, ...(syn.get(w) || [])]);
        const grown = [];
        for (const prefix of partial)
            for (const opt of options)
                grown.push(prefix === '' ? opt : prefix + ' ' + opt);
        partial = grown;
    }

    const answer = [...new Set(partial)].sort();
    return answer;
}
