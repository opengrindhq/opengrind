function beautifulSubstrings(s, k) {
    const n = s.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        for (let end = start; end < n; end++) {
            let vowels = 0, consonants = 0;
            for (let i = start; i <= end; i++) {
                const letter = s[i];
                if ("aeiou".includes(letter)) {
                    vowels++;
                } else {
                    consonants++;
                }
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
