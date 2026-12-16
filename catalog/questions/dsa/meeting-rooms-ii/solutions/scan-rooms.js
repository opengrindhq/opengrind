/**
 * @param {number[][]} intervals
 * @return {number}
 */
function minRooms(intervals) {
    const meetings = [...intervals].sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    const roomEnds = []; // for each room, the time it is next free
    for (const [start, end] of meetings) {
        let placed = false;
        for (let r = 0; r < roomEnds.length; r++) {
            const freeAt = roomEnds[r];
            if (freeAt <= start) {
                roomEnds[r] = end;
                placed = true;
                break;
            }
        }
        if (!placed) {
            roomEnds.push(end); // every room is busy: open a new one
        }
    }
    return roomEnds.length;
}
