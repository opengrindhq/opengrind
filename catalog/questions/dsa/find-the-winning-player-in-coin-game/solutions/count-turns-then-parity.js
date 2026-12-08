/**
 * @param {number} x
 * @param {number} y
 * @return {string}
 */
function winningPlayer(x, y) {
    const turns = Math.min(x, Math.floor(y / 4));
    return turns % 2 === 1 ? "Alice" : "Bob";
}
