function canBalance(s) {
    const n = s.length;
    // memo[i][j] says whether s[i..j-1] can be filled into a balanced sequence; null means not worked out yet.
    const memo = Array.from({length: n + 1}, () => new Array(n + 1).fill(null));

    const compatible = (a, b) => {
        if (a === 'X' || b === 'X') {
            return '([{X'.includes(a) && ')]}X'.includes(b);
        }
        return (a === '(' && b === ')') || (a === '[' && b === ']') || (a === '{' && b === '}');
    };

    const solve = (i, j) => {
        if (i === j) return true;
        if ((j - i) % 2 === 1) return false;
        if (memo[i][j] !== null) return memo[i][j];
        for (let k = i + 1; k < j; k += 2) {
            // Pair s[i] with s[k]. That leaves two parts: inner..k-1 inside the pair and rest..j-1 after it.
            const first = s[i], partner = s[k];
            const inner = i + 1, rest = k + 1;
            const fits = compatible(first, partner);
            const inside = fits && solve(inner, k);
            const after = inside && solve(rest, j);
            const works = fits && inside && after;
            memo[i][j] = works;
            if (works) break;
        }
        return memo[i][j];
    };
    return solve(0, n);
}
