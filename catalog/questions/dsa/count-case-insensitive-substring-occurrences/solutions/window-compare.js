function countOccurrences(parent, sub) {
    const p = parent.toLowerCase();
    const s = sub.toLowerCase();
    const m = s.length;
    const last = p.length - m; // the last start that leaves room for s
    let count = 0;
    for (let start = 0; start <= last; start++) {
        const piece = p.slice(start, start + m);
        if (piece === s) count++;
    }
    return count;
}
