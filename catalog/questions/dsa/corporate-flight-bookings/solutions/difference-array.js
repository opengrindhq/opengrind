function corpFlightBookings(bookings, n) {
    // Index f is flight f. The spare slot n + 1 takes back the seats of bookings that end at flight n.
    const diff = new Array(n + 2).fill(0);
    for (const [first, last, seats] of bookings) {
        diff[first] += seats;
        diff[last + 1] -= seats;
    }
    const answer = [];
    let total = 0;
    for (let flight = 1; flight <= n; flight++) {
        total += diff[flight];
        answer.push(total);
    }
    return answer;
}
