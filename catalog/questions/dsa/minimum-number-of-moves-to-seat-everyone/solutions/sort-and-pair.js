/**
 * @param {number[]} seats
 * @param {number[]} students
 * @return {number}
 */
function minMovesToSeat(seats, students) {
    const seatLine = [...seats].sort((a, b) => a - b);
    const studentLine = [...students].sort((a, b) => a - b);
    let total = 0;
    for (let i = 0; i < seatLine.length; i++) {
        const student = studentLine[i], seat = seatLine[i];
        const walk = Math.abs(student - seat);
        total += walk;
    }
    return total;
}
