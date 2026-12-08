function removeConsecutiveDuplicates(s) {
    const kept = [];
    for (const ch of s) {
        if (kept.length === 0 || kept[kept.length - 1] !== ch) {
            kept.push(ch);
        }
    }
    return kept.join('');
}
