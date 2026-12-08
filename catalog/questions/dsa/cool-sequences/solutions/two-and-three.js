function coolSequence(n) {
    if (n <= 2) return [-1];
    if (n === 3) return [2, 3, 25];
    const pool = [];
    for (let x = 4; x <= 60000; x++) if (x % 2 === 0 || x % 3 === 0) pool.push(x);
    const k = n - 2;
    const chosen = pool.slice(0, k);
    let total = 0;
    for (const x of chosen) total += x;
    const d = ((1 - total) % 6 + 6) % 6;
    if (d !== 0) {
        const byRes = [null, null, null, null, null, null];
        for (const x of chosen) if (byRes[x % 6] === null) byRes[x % 6] = x;
        for (let i = k; i < pool.length; i++) {
            const y = pool[i];
            const need = ((y - d) % 6 + 6) % 6;
            if (byRes[need] !== null) {
                chosen[chosen.indexOf(byRes[need])] = y;
                break;
            }
        }
    }
    return [2, 3, ...chosen];
}
