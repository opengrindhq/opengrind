function countOccurrences(parent, sub) {
    const p = parent.toLowerCase();
    const s = sub.toLowerCase();
    let count = 0;
    for (let i = 0; i + s.length <= p.length; i++) {
        if (p.startsWith(s, i)) count++;
    }
    return count;
}
