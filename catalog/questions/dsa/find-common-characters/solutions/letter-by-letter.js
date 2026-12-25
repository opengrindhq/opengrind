/**
 * @param {string[]} words
 * @return {string[]}
 */
function commonChars(words) {
    const rest = words.slice(1).map((word) => [...word]); // the copies still unused in every other word
    const answer = [];
    for (const letter of words[0]) {
        if (rest.every((word) => word.includes(letter))) {
            const places = rest.map((word) => word.indexOf(letter));
            rest.forEach((word, w) => word.splice(places[w], 1)); // each copy pairs up only once
            answer.push(letter);
        }
    }
    return answer;
}
