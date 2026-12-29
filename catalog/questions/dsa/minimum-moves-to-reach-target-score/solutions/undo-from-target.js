/**
 * @param {number} target
 * @param {number} maxDoubles
 * @return {number}
 */
function minMoves(target, maxDoubles) {
    let moves = 0;
    while (target > 1 && maxDoubles > 0) {
        moves++;
        if (target % 2 === 1) {
            // Doubling never gives an odd number, so the last move was an add. Undo it.
            target -= 1;
        } else {
            // Undo a doubling now: spent on a smaller number, it would skip less.
            maxDoubles -= 1;
            target = target / 2;
        }
    }
    // Either the target is back at 1, or only adds are left to climb from 1 to it.
    const adds = target - 1;
    const total = moves + adds;
    return total;
}
