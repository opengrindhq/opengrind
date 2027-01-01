function coolSequence(n) {
    if (n <= 2) return [-1];
    if (n === 3) return [2, 3, 25];
    const picks = [2, 3];
    let total = 5;
    let x = 4;
    while (picks.length < n && x <= 60000) {
        if (x % 2 === 0 || x % 3 === 0) {
            picks.push(x);
            total += x;
        }
        x++;
    }
    const over = total % 6;
    if (over === 0) return picks;
    // left[r] is the first pick after 2 and 3 that leaves r when divided by 6, or 0.
    const left = [0, 0, 0, 0, 0, 0];
    for (let i = 2; i < picks.length; i++) {
        const p = picks[i];
        if (left[p % 6] === 0) left[p % 6] = p;
    }
    for (let spare = x; spare <= 60000; spare++) {
        if (spare % 2 === 0 || spare % 3 === 0) {
            const grown = total + spare;
            const need = grown % 6;
            const old = left[need];
            if (old > 0) {
                picks[picks.indexOf(old)] = spare;
                total = grown - old;
                break;
            }
        }
    }
    return picks;
}
