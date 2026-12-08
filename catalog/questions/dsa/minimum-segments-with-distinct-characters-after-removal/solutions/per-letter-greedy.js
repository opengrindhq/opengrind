function minSegments(s) {
    let best = Infinity;
    for (const letter of 'abcdefghijklmnopqrstuvwxyz') {
        const t = s.split(letter).join('');
        const last = new Array(26).fill(-1);
        let count = 0, start = 0;
        for (let i = 0; i < t.length; i++) {
            const c = t.charCodeAt(i) - 97;
            if (last[c] >= start) {
                count++;
                start = i;
            }
            last[c] = i;
        }
        if (t.length > 0) count++;
        best = Math.min(best, count);
    }
    return best;
}
