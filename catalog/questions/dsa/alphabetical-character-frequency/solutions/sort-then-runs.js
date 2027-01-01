function charCounts(s) {
    const ordered = [...s].sort(); // every character of s, lowest code first
    const out = [];
    let start = 0;
    while (start < ordered.length) {
        const c = ordered[start];
        let end = start;
        while (end < ordered.length && ordered[end] === c) end++;
        const length = end - start;
        if (c !== ' ') out.push(`${c} ${length}`);
        start = end;
    }
    return out;
}
