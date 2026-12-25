/**
 * @param {string} text
 * @return {number}
 */
function maxNumberOfBalloons(text) {
    const counts = new Map();
    for (const letter of text) {
        counts.set(letter, (counts.get(letter) ?? 0) + 1);
    }

    let copies = text.length; // more than enough: every letter below can only lower it
    for (const [wanted, needed] of [["b", 1], ["a", 1], ["l", 2], ["o", 2], ["n", 1]]) {
        const have = counts.get(wanted) ?? 0;
        const limit = Math.floor(have / needed); // the copies this one letter is enough for
        copies = Math.min(copies, limit);
    }
    return copies;
}
