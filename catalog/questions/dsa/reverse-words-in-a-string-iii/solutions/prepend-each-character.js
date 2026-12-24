function reverseWords(s) {
    const words = [];
    for (const word of s.split(" ")) {
        let reversedWord = "";
        for (const ch of word) {
            reversedWord = ch + reversedWord;
        }
        words.push(reversedWord);
    }
    return words.join(" ");
}
