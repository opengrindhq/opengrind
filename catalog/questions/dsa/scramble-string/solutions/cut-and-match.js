function isScramble(s1, s2) {
    const n = s1.length;
    // memo[a][b][length]: can the piece of s1 starting at a become the piece of s2 starting at b?
    const memo = Array.from({ length: n }, () => Array.from({ length: n }, () => new Array(n + 1).fill(null)));
    const sortedLetters = (piece) => piece.split('').sort().join('');

    function same(a, b, length) {
        if (memo[a][b][length] !== null) {
            return memo[a][b][length];
        }
        const piece1 = s1.slice(a, a + length);
        const piece2 = s2.slice(b, b + length);
        let match = piece1 === piece2;
        // Pieces with different letters can never match, so only cut when the letters agree.
        if (!match && sortedLetters(piece1) === sortedLetters(piece2)) {
            let fits = false;
            for (let cut = 1; cut < length; cut++) {
                const rest = length - cut;
                // Kept in order: s1's first part must sit at the front of s2's piece.
                let first = b;
                let second = b + cut;
                let firstFits = same(a, first, cut);
                let secondFits = firstFits && same(a + cut, second, rest);
                fits = firstFits && secondFits;
                if (!fits) {
                    // Swapped: it must sit at the end, behind the other part.
                    first = b + rest;
                    second = b;
                    firstFits = same(a, first, cut);
                    secondFits = firstFits && same(a + cut, second, rest);
                    fits = firstFits && secondFits;
                }
                if (fits) {
                    break;
                }
            }
            match = fits;
        }
        memo[a][b][length] = match;
        return match;
    }

    return same(0, 0, n);
}
