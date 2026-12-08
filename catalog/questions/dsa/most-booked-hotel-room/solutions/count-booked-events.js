/**
 * @param {string[]} events
 * @return {string}
 */
function mostBookedRoom(events) {
    const counts = new Map();
    for (const event of events) {
        if (event[0] === '+') {
            const room = event.slice(1);
            counts.set(room, (counts.get(room) || 0) + 1);
        }
    }
    let best = null;
    let bestCount = 0;
    for (const [room, count] of counts) {
        if (count > bestCount || (count === bestCount && room < best)) {
            best = room;
            bestCount = count;
        }
    }
    return best;
}
