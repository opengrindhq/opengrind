function getWinner(arr, k) {
    const line = [...arr];
    let streak = 0;
    // n wins in a row means the champion has beaten every other number, so it is the largest.
    while (streak < k && streak < arr.length) {
        const champion = line[0], challenger = line[1];
        let loser;
        if (champion > challenger) {
            streak++;
            loser = line.splice(1, 1)[0];
        } else {
            streak = 1;
            loser = line.shift();
        }
        line.push(loser);
    }
    return line[0];
}
