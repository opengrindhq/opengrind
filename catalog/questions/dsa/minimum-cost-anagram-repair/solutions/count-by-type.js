function minRepairCost(s, t) {
    const sCount = new Array(26).fill(0);
    const tCount = new Array(26).fill(0);
    for (const letter of s) sCount[letter.charCodeAt(0) - 97]++;
    for (const letter of t) tCount[letter.charCodeAt(0) - 97]++;
    // A letter both strings have costs nothing, so pair those copies first.
    const sLeft = new Array(26).fill(0);
    const tLeft = new Array(26).fill(0);
    let left = 0;
    for (let i = 0; i < 26; i++) {
        const same = Math.min(sCount[i], tCount[i]);
        sLeft[i] = sCount[i] - same;
        tLeft[i] = tCount[i] - same;
        left += sLeft[i];
    }
    let sVowels = 0, tVowels = 0;
    for (const vowel of 'aeiou') {
        sVowels += sLeft[vowel.charCodeAt(0) - 97];
        tVowels += tLeft[vowel.charCodeAt(0) - 97];
    }
    const sConsonants = left - sVowels;
    const tConsonants = left - tVowels;
    // A vowel paired with a consonant costs 1, and it can go either way.
    const toConsonant = Math.min(sVowels, tConsonants);
    const toVowel = Math.min(sConsonants, tVowels);
    const crossing = toConsonant + toVowel;
    const allAtTwo = 2 * left;
    const total = allAtTwo - crossing;
    return total;
}
