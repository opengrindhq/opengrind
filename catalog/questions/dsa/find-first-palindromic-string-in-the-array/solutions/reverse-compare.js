function firstPalindrome(words) {
    for (const word of words) {
        const backwards = word.split("").reverse().join("");
        if (word === backwards) return word;
    }
    return "";
}
