function numOfStrings(patterns, word) {
    let count = 0;
    for (const p of patterns) {
        const m = p.length;
        const last = word.length - m;  // the last start where p fits
        for (let start = 0; start <= last; start++) {
            const window = word.slice(start, start + m);
            if (window === p) {
                count++;
                break;
            }
        }
    }
    return count;
}
