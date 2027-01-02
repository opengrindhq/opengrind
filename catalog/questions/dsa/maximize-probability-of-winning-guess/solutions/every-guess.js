function bestGuess(n, rival) {
    let best = 1;
    let bestWins = 0;
    for (let guess = 1; guess <= n; guess++) {
        let wins = 0;
        for (let draw = 1; draw <= n; draw++) {
            if (Math.abs(draw - guess) < Math.abs(draw - rival)) wins++; // a tie goes to the rival
        }
        // Strictly more, so the smallest of equal guesses stays.
        if (wins > bestWins) {
            best = guess;
            bestWins = wins;
        }
    }
    return best;
}
