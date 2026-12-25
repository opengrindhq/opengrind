function countPrefixSuffixPairs(words) {
    let count = 0;
    for (let i = 0; i < words.length; i++) {
        for (let j = i + 1; j < words.length; j++) {
            const earlier = words[i];
            const later = words[j];
            const starts = later.startsWith(earlier);
            const ends = later.endsWith(earlier);
            if (starts && ends) count++;
        }
    }
    return count;
}
