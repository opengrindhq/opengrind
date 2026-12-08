function isScramble(s1, s2) {
    const memo = new Map();
    const sortLetters = (text) => text.split('').sort().join('');

    function solve(a, b, len) {
        const key = (a * 31 + b) * 31 + len;
        if (memo.has(key)) {
            return memo.get(key);
        }
        let ok = false;
        if (s1.substr(a, len) === s2.substr(b, len)) {
            ok = true;
        } else if (sortLetters(s1.substr(a, len)) === sortLetters(s2.substr(b, len))) {
            for (let cut = 1; cut < len && !ok; cut++) {
                if (solve(a, b, cut) && solve(a + cut, b + cut, len - cut)) {
                    ok = true;
                } else if (solve(a, b + len - cut, cut) && solve(a + cut, b, len - cut)) {
                    ok = true;
                }
            }
        }
        memo.set(key, ok);
        return ok;
    }

    return solve(0, 0, s1.length);
}
