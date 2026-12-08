/**
 * @param {number[]} row
 * @return {number}
 */
function minSwapsCouples(row) {
    const n = row.length;
    const seatOf = new Array(n);
    for (let seat = 0; seat < n; seat++) seatOf[row[seat]] = seat;
    let swaps = 0;
    // The partner of person p is p ^ 1, since couple c is people 2c and 2c + 1.
    for (let seat = 0; seat < n; seat += 2) {
        const partner = row[seat] ^ 1;
        const where = seatOf[partner];
        if (where !== seat + 1) {
            const other = row[seat + 1];
            row[seat + 1] = partner;
            row[where] = other;
            seatOf[partner] = seat + 1;
            seatOf[other] = where;
            swaps++;
        }
    }
    return swaps;
}
