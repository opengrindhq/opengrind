function findTheWinner(n, k) {
    // seat is the winner's place, counted from 0 at the round's first friend.
    let seat = 0;
    for (let size = 2; size <= n; size++) {
        // In a circle one friend bigger, the same friend sits k seats further on.
        const moved = seat + k;
        seat = moved % size;
    }
    return seat + 1;
}
