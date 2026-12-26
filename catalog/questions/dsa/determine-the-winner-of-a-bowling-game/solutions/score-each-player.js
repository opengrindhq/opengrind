/**
 * @param {number[]} player1
 * @param {number[]} player2
 * @return {number}
 */
function isWinner(player1, player2) {
    function score(pins) {
        let total = 0;
        for (let i = 0; i < pins.length; i++) {
            const x = pins[i];
            const strikeRecent = (i >= 1 && pins[i - 1] === 10) || (i >= 2 && pins[i - 2] === 10);
            const turnScore = strikeRecent ? 2 * x : x;
            total += turnScore;
        }
        return total;
    }

    const a = score(player1);
    const b = score(player2);
    if (a > b) {
        return 1;
    }
    if (b > a) {
        return 2;
    }
    return 0;
}
