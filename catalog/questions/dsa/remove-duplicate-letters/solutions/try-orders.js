/**
 * @param {string} s
 * @return {string}
 */
function removeDuplicateLetters(s) {
    const candidate = [...new Set(s)].sort();
    do {
        let found = ""; // the start of the candidate that we have met so far, in order
        const spots = []; // where in s each of those letters stands
        for (let i = 0; i < s.length; i++) {
            if (found.length < candidate.length && s[i] === candidate[found.length]) {
                found += s[i];
                spots.push(i);
            }
        }
        if (found.length === candidate.length) {
            return candidate.join("");
        }
    } while (nextOrder(candidate));
    return "";
}

// Rearranges the letters into the next order in the dictionary. False when this was the last one.
function nextOrder(a) {
    let i = a.length - 2;
    while (i >= 0 && a[i] >= a[i + 1]) i--;
    if (i < 0) return false;
    let j = a.length - 1;
    while (a[j] <= a[i]) j--;
    [a[i], a[j]] = [a[j], a[i]];
    for (let l = i + 1, r = a.length - 1; l < r; l++, r--) {
        [a[l], a[r]] = [a[r], a[l]];
    }
    return true;
}
