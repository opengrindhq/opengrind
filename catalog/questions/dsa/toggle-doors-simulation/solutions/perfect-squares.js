function toggleDoors(n) {
    // Only the doors numbered 1 * 1, 2 * 2, 3 * 3 and so on end open.
    const doors = new Array(n).fill('0');
    let i = 1;
    let square = 1;
    while (square <= n) {
        doors[square - 1] = '1';
        i++;
        square = i * i;
    }
    return doors.join('');
}
