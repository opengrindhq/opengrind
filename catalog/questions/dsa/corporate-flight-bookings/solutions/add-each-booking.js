function corpFlightBookings(bookings, n) {
    const answer = new Array(n).fill(0);
    for (const [first, last, seats] of bookings) {
        for (let flight = first; flight <= last; flight++) {
            answer[flight - 1] += seats;
        }
    }
    return answer;
}
