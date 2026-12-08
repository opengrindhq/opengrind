function canBalance(s) {
    const n = s.length;
    const compatible = (a, b) => {
        if (a === 'X' || b === 'X') {
            return (a === 'X' || a === '(' || a === '[' || a === '{') && (b === 'X' || b === ')' || b === ']' || b === '}');
        }
        return (a === '(' && b === ')') || (a === '[' && b === ']') || (a === '{' && b === '}');
    };
    const memo = Array.from({length: n + 1}, () => new Array(n + 1).fill(null));
    const solve = (i, j) => {
        if (i === j) return true;
        if ((j - i) % 2 === 1) return false;
        if (memo[i][j] !== null) return memo[i][j];
        let result = false;
        for (let k = i + 1; k < j && !result; k += 2) {
            if (compatible(s[i], s[k]) && solve(i + 1, k) && solve(k + 1, j)) result = true;
        }
        memo[i][j] = result;
        return result;
    };
    return solve(0, n);
}
