function toggleDoors(n) {
    const doors = new Array(n).fill('0');
    for (let i = 1; i * i <= n; i++) {
        doors[i * i - 1] = '1';
    }
    return doors.join('');
}
