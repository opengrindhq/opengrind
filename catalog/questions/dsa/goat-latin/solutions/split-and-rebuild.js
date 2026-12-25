/**
 * @param {string} sentence
 * @return {string}
 */
function toGoatLatin(sentence) {
    const vowels = "aeiouAEIOU";
    const words = sentence.split(" ");
    const out = [];
    for (let place = 1; place <= words.length; place++) {
        const word = words[place - 1];
        const first = word[0];
        const base = vowels.includes(first) ? word : word.slice(1) + first;
        const ending = "ma" + "a".repeat(place);
        const changed = base + ending;
        out.push(changed);
    }
    return out.join(" ");
}
