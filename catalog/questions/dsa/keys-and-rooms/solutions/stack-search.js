function canVisitAllRooms(rooms) {
    const entered = new Array(rooms.length).fill(false);
    const stack = [0];
    entered[0] = true;
    let count = 1;
    while (stack.length > 0) {
        const room = stack.pop();
        for (const key of rooms[room]) {
            if (!entered[key]) {
                entered[key] = true;
                count++;
                stack.push(key);
            }
        }
    }
    return count === rooms.length;
}
