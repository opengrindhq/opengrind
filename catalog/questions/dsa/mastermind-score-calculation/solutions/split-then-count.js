function mastermindScore(original, guess) {
    let score = 0;
    const left = {};
    for (let i = 0; i < original.length; i++) {
        if (original[i] === guess[i]) score += 2;
        else left[original[i]] = (left[original[i]] || 0) + 1;
    }
    for (let i = 0; i < guess.length; i++) {
        if (original[i] !== guess[i] && (left[guess[i]] || 0) > 0) {
            score++;
            left[guess[i]]--;
        }
    }
    return score;
}
