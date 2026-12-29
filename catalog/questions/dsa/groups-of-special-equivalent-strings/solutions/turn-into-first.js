/**
 * @param {string[]} words
 * @return {number}
 */
function numSpecialEquivGroups(words) {
    const firsts = [];
    for (const word of words) {
        let joined = false;
        for (const first of firsts) {
            if (canBecome(word, first)) {
                joined = true;
                break;
            }
        }
        if (!joined) {
            firsts.push(word);
        }
    }
    return firsts.length;
}

function canBecome(word, goal) {
    const letters = word.split("");
    for (let i = 0; i < letters.length; i++) {
        let j = i;
        while (j < letters.length && letters[j] !== goal[i]) {
            j += 2;
        }
        if (j >= letters.length) {
            return false;
        }
        [letters[i], letters[j]] = [letters[j], letters[i]];
    }
    return true;
}
