/**
 * @param {string[]} message
 * @param {string[]} bannedWords
 * @return {boolean}
 */
function reportSpam(message, bannedWords) {
    let hits = 0;
    for (const word of message) {
        for (const banned of bannedWords) {
            if (word === banned) {
                hits++;
                break;
            }
        }
        if (hits === 2) {
            return true;
        }
    }
    return false;
}
