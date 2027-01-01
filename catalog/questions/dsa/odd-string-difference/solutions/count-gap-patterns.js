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
    const lists = [];
    const counts = new Map();
    for (const word of words) {
        const gaps = gapList(word);
        lists.push(gaps);
        counts.set(gaps, (counts.get(gaps) || 0) + 1);
    }
    for (let i = 0; i < words.length; i++) {
        const count = counts.get(lists[i]);
        if (count === 1) return words[i];
    }
    return "";
}
