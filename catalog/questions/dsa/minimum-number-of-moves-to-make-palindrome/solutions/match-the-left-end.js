/**
 * @param {string} s
 * @return {number}
 */
function minMovesToMakePalindrome(s) {
    const chars = s.split("");
    let moves = 0;
    while (chars.length > 1) {
        const c = chars[0];
        const j = chars.lastIndexOf(c);
        if (j === 0) {
            // The only copy of c is at the front, so it has to go to the centre.
            moves += Math.floor(chars.length / 2);
            chars.shift();
        } else {
            moves += chars.length - 1 - j;
            chars.splice(j, 1);
            chars.shift();
        }
    }
    return moves;
}
