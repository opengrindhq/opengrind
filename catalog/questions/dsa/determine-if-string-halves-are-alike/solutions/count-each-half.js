/**
 * @param {string} s
 * @return {boolean}
 */
function halvesAreAlike(s) {
    const vowels = "aeiouAEIOU";
    const half = Math.floor(s.length / 2);
    let first = 0, second = 0;
    for (let i = 0; i < s.length; i++) {
        const isVowel = vowels.includes(s[i]);
        if (isVowel) {
            if (i < half) first++;
            else second++;
        }
    }
    return first === second;
}
