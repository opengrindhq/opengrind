function separateVowelsAndConsonants(s) {
    const vowelSet = "aeiouAEIOU";
    let vowels = "";
    let consonants = "";
    for (const ch of s) {
        if (vowelSet.includes(ch)) vowels += ch;
        else consonants += ch;
    }
    return [vowels, consonants];
}
