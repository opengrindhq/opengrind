function beautifulSubstrings(s, k) {
    const n = s.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        let vowels = 0, consonants = 0;
        for (let end = start; end < n; end++) {
            const letter = s[end];
            if ("aeiou".includes(letter)) {
                vowels++;
            } else {
                consonants++;
            }
            if (vowels === consonants) {
                const product = vowels * consonants;
                if (product % k === 0) {
                    total++;
                }
            }
        }
    }
    return total;
}
