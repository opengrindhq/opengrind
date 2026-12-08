/**
 * @param {string[]} message
 * @param {string[]} bannedWords
 * @return {boolean}
 */
function reportSpam(message, bannedWords) {
    const banned = new Set(bannedWords);
    let hits = 0;
    for (const word of message) {
        if (banned.has(word)) {
            hits++;
            if (hits === 2) {
                return true;
            }
        }
    }
    return false;
}
