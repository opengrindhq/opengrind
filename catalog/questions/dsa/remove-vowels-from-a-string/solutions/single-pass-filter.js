function removeVowels(text) {
    const vowels = 'aeiouAEIOU';
    let out = '';
    for (const ch of text) {
        if (!vowels.includes(ch)) {
            out += ch;
        }
    }
    return out;
}
