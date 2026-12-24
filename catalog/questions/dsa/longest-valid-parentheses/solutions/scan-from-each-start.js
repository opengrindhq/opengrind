function longestValidParentheses(s) {
    let best = 0;
    const n = s.length;
    for (let i = 0; i < n; i++) {
        let balance = 0;
        let longest = 0; // the longest balanced piece that starts at i
        for (let j = i; j < n; j++) {
            balance += s[j] === "(" ? 1 : -1;
            if (balance < 0) break; // a ")" with no partner: every longer piece from i holds it too
            if (balance === 0) longest = j - i + 1;
        }
        best = Math.max(best, longest);
    }
    return best;
}
