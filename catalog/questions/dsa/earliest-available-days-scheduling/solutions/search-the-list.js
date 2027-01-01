/**
 * @param {number[]} occupied
 * @param {number} m
 * @return {string}
 */
function scheduleMatches(occupied, m) {
    const last = occupied.reduce((a, b) => Math.max(a, b), 0);
    const tokens = [];
    let booked = 0;
    for (let day = 1; day <= last; day++) {
        let blocked = false;
        for (let i = 0; i < occupied.length; i++) {
            if (occupied[i] === day) {
                blocked = true;
                break;
            }
        }
        if (!blocked && booked < m) {
            tokens.push("X");
            booked++;
        } else {
            tokens.push(String(day));
        }
    }
    if (booked < m) return "No schedule";
    return tokens.join(" ");
}
