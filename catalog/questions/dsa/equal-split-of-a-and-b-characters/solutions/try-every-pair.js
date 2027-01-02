function equalSplitCuts(text) {
    const countA = (s) => {
        let count = 0;
        for (const c of s) {
            if (c === 'a') count++;
        }
        return count;
    };
    const n = text.length;
    const totalA = countA(text);
    const halfA = Math.floor(totalA / 2);
    const halfB = Math.floor((n - totalA) / 2);
    for (let i = 0; i <= n; i++) {
        for (let j = i + 1; j <= n; j++) {
            const piece = text.slice(i, j);
            const a = countA(piece);
            const b = piece.length - a;
            if (a === halfA && b === halfB) return [i, j];
        }
    }
    return [];
}
