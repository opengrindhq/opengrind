/**
 * @param {string} sentence
 * @return {string}
 */
function toGoatLatin(sentence) {
    const vowels = "aeiouAEIOU";
    return sentence.split(" ").map((word, index) => {
        const changed = vowels.includes(word[0]) ? word : word.slice(1) + word[0];
        return changed + "ma" + "a".repeat(index + 1);
    }).join(" ");
}
