function substringXorQueries(s, queries) {
    const longest = 30;  // a value below 2^30 needs at most 30 binary digits
    const found = new Map();  // value -> [start, end] of its shortest substring, the earliest one when lengths tie
    const n = s.length;
    for (let start = 0; start < n; start++) {
        let value = 0;
        for (let end = start; end < Math.min(n, start + longest); end++) {
            const digit = Number(s[end]);
            const doubled = value * 2;
            value = doubled + digit;
            const length = end - start + 1;
            const kept = found.get(value);
            const keptLength = kept ? kept[1] - kept[0] + 1 : longest + 1;  // none yet: longer than any
            if (length < keptLength) found.set(value, [start, end]);
        }
    }
    const answers = [];
    for (const [first, second] of queries) {
        const target = first ^ second;
        const [left, right] = found.get(target) ?? [-1, -1];
        answers.push([left, right]);
    }
    return answers;
}
