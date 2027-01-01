// The gaps joined with commas, such as "1,1": equal texts mean equal lists.
function gapList(word) {
    const places = [];
    for (const letter of word) places.push(letter.charCodeAt(0) - "a".charCodeAt(0));
    const gaps = [];
    for (let i = 0; i + 1 < places.length; i++) {
        gaps.push(places[i + 1] - places[i]);
    }
    const key = gaps.join(",");
    return key;
}

/**
 * @param {string[]} words
 * @return {string}
 */
function oddString(words) {
    const lists = words.map((word) => gapList(word));
    for (let i = 0; i < words.length; i++) {
        const twins = []; // the other words with the same gap list as words[i]
        for (let j = 0; j < words.length; j++) {
            if (j !== i && lists[j] === lists[i]) twins.push(j);
        }
        if (twins.length === 0) return words[i];
    }
    return "";
}
