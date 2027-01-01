/**
 * @param {number} x
 * @param {number} y
 * @return {string}
 */
function winningPlayer(x, y) {
    let player = "Alice", other = "Bob";
    while (true) {
        const can_move = x >= 1 && y >= 4;  // a turn is always one coin worth 75 and four worth 10
        if (!can_move) return other;        // the player to move is stuck, so the other one wins
        x -= 1;
        y -= 4;
        [player, other] = [other, player];
    }
}
