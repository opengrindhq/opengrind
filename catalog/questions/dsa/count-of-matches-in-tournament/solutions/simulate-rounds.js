/**
 * @param {number} n
 * @return {number}
 */
function numberOfMatches(n) {
    let matches = 0;
    while (n > 1) {
        const played = Math.floor(n / 2);
        const bye = n % 2;  // an odd count leaves one team without a partner
        matches += played;
        n = played + bye;  // the winners move on, and so does the team with the bye
    }
    return matches;
}
