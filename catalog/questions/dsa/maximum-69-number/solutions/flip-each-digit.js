function maximum69Number(num) {
    const s = String(num);
    let best = num;
    for (let i = 0; i < s.length; i++) {
        const flipped = s[i] === '9' ? '6' : '9';
        const candidate = s.slice(0, i) + flipped + s.slice(i + 1);
        best = Math.max(best, Number(candidate));
    }
    return best;
}
