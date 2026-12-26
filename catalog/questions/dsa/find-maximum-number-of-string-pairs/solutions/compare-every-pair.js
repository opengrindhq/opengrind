/**
 * @param {string[]} words
 * @return {number}
 */
function maximumNumberOfStringPairs(words) {
    let pairs = 0;
    for (let i = 0; i < words.length - 1; i++) {
        for (let j = i + 1; j < words.length; j++) {
            const reverse = words[j].split("").reverse().join("");
            if (words[i] === reverse) {
                pairs++;
            }
        }
    }
    return pairs;
}
