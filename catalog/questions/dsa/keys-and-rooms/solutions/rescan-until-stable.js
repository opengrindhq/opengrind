function canVisitAllRooms(rooms) {
    const entered = new Array(rooms.length).fill(false);
    entered[0] = true;
    let count = 1;
    let changed = true;
    while (changed) {
        changed = false;
        for (let room = 0; room < rooms.length; room++) {
            if (entered[room]) {
                for (const key of rooms[room]) {
                    if (!entered[key]) {
                        entered[key] = true;
                        count++;
                        changed = true;
                    }
                }
            }
        }
    }
    return count === rooms.length;
}
