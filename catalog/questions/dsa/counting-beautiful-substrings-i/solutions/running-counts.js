function beautifulSubstrings(s, k) {
    const n = s.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        let vowels = 0, consonants = 0;
        for (let end = start; end < n; end++) {
            if ("aeiou".includes(s[end])) {
                vowels++;
            } else {
                consonants++;
            }
            if (vowels === consonants && (vowels * consonants) % k === 0) {
                total++;
            }
        }
    }
    return total;
}
