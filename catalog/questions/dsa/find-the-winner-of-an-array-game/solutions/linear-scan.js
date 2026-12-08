function getWinner(arr, k) {
    let winner = arr[0];
    let streak = 0;
    for (let i = 1; i < arr.length; i++) {
        if (arr[i] > winner) {
            winner = arr[i];
            streak = 1;
        } else {
            streak++;
        }
        if (streak === k) {
            return winner;
        }
    }
    return winner;
}
