function corpFlightBookings(bookings, n) {
    // Index f is flight f, and index 0 stays unused. Slot n + 1 is for bookings that end at flight n.
    const diff = new Array(n + 2).fill(0);
    for (const [first, last, seats] of bookings) {
        diff[first] += seats;
        const after = last + 1; // the first flight the booking doesn't cover
        diff[after] -= seats;
    }
    const answer = [];
    let total = 0;
    for (let flight = 1; flight <= n; flight++) {
        total += diff[flight];
        answer.push(total);
    }
    return answer;
}
