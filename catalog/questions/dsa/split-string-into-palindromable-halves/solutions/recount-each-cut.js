// The letters that appear an odd number of times in s[from..to-1].
function oddLetters(s, from, to) {
    const counts = new Array(26).fill(0);
    for (let i = from; i < to; i++) counts[s.charCodeAt(i) - 97]++;
    let odd = '';
    for (let letter = 0; letter < 26; letter++) {
        if (counts[letter] % 2 === 1) odd += String.fromCharCode(97 + letter);
    }
    return odd;
}

function canSplit(s) {
    for (let cut = 1; cut < s.length; cut++) {
        const leftOdd = oddLetters(s, 0, cut);
        const rightOdd = oddLetters(s, cut, s.length);
        if (leftOdd.length <= 2 && rightOdd.length <= 2) return true;
    }
    return false;
}
