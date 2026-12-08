function findTheWinner(n, k) {
    let seat = 0;
    for (let size = 2; size <= n; size++) {
        seat = (seat + k) % size;
    }
    return seat + 1;
}
