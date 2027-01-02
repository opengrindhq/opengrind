// Moves to the next arrangement in alphabetical order; false after the last one.
function nextArrangement(letters) {
    let i = letters.length - 2;
    while (i >= 0 && letters[i] >= letters[i + 1]) i--;
    if (i < 0) return false;
    let j = letters.length - 1;
    while (letters[j] <= letters[i]) j--;
    [letters[i], letters[j]] = [letters[j], letters[i]];
    for (let a = i + 1, b = letters.length - 1; a < b; a++, b--) {
        [letters[a], letters[b]] = [letters[b], letters[a]];
    }
    return true;
}

function makeAntiPalindrome(s) {
    const n = s.length, m = n >> 1;
    const letters = s.split("").sort();
    do {
        let clash = -1;
        for (let i = 0; i < m; i++) {
            if (letters[i] === letters[n - 1 - i]) { clash = i; break; }
        }
        if (clash === -1) return letters.join("");
    } while (nextArrangement(letters));
    return "-1";
}
