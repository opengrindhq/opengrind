function getWinner(arr, k) {
    let champion = arr[0];
    let streak = 0;
    for (let i = 1; i < arr.length; i++) {
        const challenger = arr[i];
        if (challenger > champion) {
            champion = challenger;
            streak = 1; // it has just won the round that made it champion
        } else {
            streak++;
        }
        if (streak === k) {
            return champion;
        }
    }
    // Everyone has been faced, so the champion is the largest number and never loses again.
    return champion;
}
