function longestPalindrome(s, t) {
    // Every piece of s, the empty one included, is joined with every piece of t, the empty one included.
    let longest = "";
    for (let i = 0; i <= s.length; i++) {
        for (let j = i; j <= s.length; j++) {
            const first = s.slice(i, j);
            for (let k = 0; k <= t.length; k++) {
                for (let l = k; l <= t.length; l++) {
                    const word = first + t.slice(k, l);
                    if (word.length > longest.length && isPalindrome(word)) longest = word;
                }
            }
        }
    }
    return longest.length;
}

function isPalindrome(w) {
    for (let a = 0, b = w.length - 1; a < b; a++, b--) {
        if (w[a] !== w[b]) return false;
    }
    return true;
}
