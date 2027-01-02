/**
 * @param {number[]} occupied
 * @param {number} m
 * @return {string}
 */
function scheduleMatches(occupied, m) {
    const last = occupied.reduce((a, b) => Math.max(a, b), 0);
    const blocked = new Array(last + 1).fill(false);
    let free = last;
    for (const listed of occupied) {
        if (!blocked[listed]) {
            blocked[listed] = true;
            free--;
        }
    }
    if (m > free) return "No schedule";
    const tokens = [];
    let booked = 0;
    for (let day = 1; day <= last; day++) {
        if (!blocked[day] && booked < m) {
            tokens.push("X");
            booked++;
        } else {
            tokens.push(String(day));
        }
    }
    return tokens.join(" ");
}
