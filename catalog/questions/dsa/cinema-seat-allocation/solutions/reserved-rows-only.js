const LEFT = (1 << 2) | (1 << 3) | (1 << 4) | (1 << 5);
const MIDDLE = (1 << 4) | (1 << 5) | (1 << 6) | (1 << 7);
const RIGHT = (1 << 6) | (1 << 7) | (1 << 8) | (1 << 9);

function maxNumberOfFamilies(n, reservedSeats) {
    const taken = new Map();
    for (const [row, seat] of reservedSeats) {
        taken.set(row, (taken.get(row) || 0) | (1 << seat));
    }
    const emptyRows = n - taken.size;
    let total = 2 * emptyRows; // every row nobody touched seats two groups
    for (const seats of taken.values()) {
        const leftFree = (seats & LEFT) === 0;
        const middleFree = (seats & MIDDLE) === 0;
        const rightFree = (seats & RIGHT) === 0;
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
