/**
 * @param {number[]} seats
 * @param {number[]} students
 * @return {number}
 */
function minMovesToSeat(seats, students) {
    const s = [...seats].sort((a, b) => a - b);
    const t = [...students].sort((a, b) => a - b);
    let moves = 0;
    for (let i = 0; i < s.length; i++) {
        moves += Math.abs(s[i] - t[i]);
    }
    return moves;
}
