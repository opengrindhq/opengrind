/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function beautifulSubstrings(s, k) {
    let count = 0;
    for (let start = 0; start < s.length; start++) {
        let vowels = 0, consonants = 0;
        for (let end = start; end < s.length; end++) {
            if ("aeiou".includes(s[end])) {
                vowels++;
            } else {
                consonants++;
            }
            const product = vowels * consonants;
            if (vowels === consonants && product % k === 0) count++;
        }
    }
    return count;
}
