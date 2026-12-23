function isMatch(s, p) {
    // Does the text from letter i on match the pattern from place j on?
    function go(i, j) {
        let choice, matches;
        if (j === p.length) {
            matches = i === s.length;
            return matches;
        }
        const first = i < s.length && (p[j] === s[i] || p[j] === '.');
        if (j + 1 < p.length && p[j + 1] === '*') {
            choice = 'skip'; // zero copies: move past the letter and its star
            const skip = go(i, j + 2);
            choice = 'take'; // one more copy: use up a letter and stay at the same star
            const take = !skip && first && go(i + 1, j);
            matches = skip || take;
        } else {
            choice = 'match';
            matches = first && go(i + 1, j + 1);
        }
        return matches;
    }

    const answer = go(0, 0);
    return answer;
}
