function generatePalindromes(s) {
    const half = new Map();
    for (const ch of s) half.set(ch, (half.get(ch) || 0) + 1);
    let odd = 0;
    let middle = "";
    for (const [ch, k] of [...half]) {
        if (k % 2 === 1) {
            odd++;
            middle = ch;
        }
        half.set(ch, Math.floor(k / 2));
    }
    const result = [];
    if (odd > 1) return result;
    const letters = [...half.keys()].sort();
    const target = Math.floor(s.length / 2);
    const left = [];
    const build = () => {
        if (left.length === target) {
            const prefix = left.join("");
            result.push(prefix + middle + [...prefix].reverse().join(""));
            return;
        }
        for (const ch of letters) {
            const k = half.get(ch);
            if (k === 0) continue;
            half.set(ch, k - 1);
            left.push(ch);
            build();
            left.pop();
            half.set(ch, k);
        }
    };
    build();
    return result;
}
