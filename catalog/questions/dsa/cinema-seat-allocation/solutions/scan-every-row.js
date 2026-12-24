/**
 * @param {number} n
 * @param {number[][]} reservedSeats
 * @return {number}
 */
function maxNumberOfFamilies(n, reservedSeats) {
    const taken = new Map();
    for (const [row, seat] of reservedSeats) {
        if (!taken.has(row)) taken.set(row, new Set());
        taken.get(row).add(seat);
    }
    const none = new Set();
    let total = 0;
    for (let row = 1; row <= n; row++) {
        const seats = taken.get(row) ?? none;
        const leftFree = isFree(seats, 2);
        const middleFree = isFree(seats, 4);
        const rightFree = isFree(seats, 6);
        let groups = 0;
        if (leftFree && rightFree) {
            groups = 2;
        } else if (leftFree || middleFree || rightFree) {
            groups = 1;
        }
        total += groups;
    }
    return total;
}

// True when none of the four seats from first on is taken.
function isFree(seats, first) {
    for (let seat = first; seat < first + 4; seat++) {
        if (seats.has(seat)) return false;
    }
    return true;
}
