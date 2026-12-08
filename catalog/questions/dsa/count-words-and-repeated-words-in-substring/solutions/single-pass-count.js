function reportWords(text, start, end) {
    const words = text.slice(start, end).split(' ').filter(w => w.length > 0);
    const counts = new Map();
    for (const w of words) counts.set(w, (counts.get(w) || 0) + 1);
    const repeated = [...counts.keys()].filter(w => counts.get(w) > 1).sort();
    return [String(words.length), ...repeated];
}
