function mastermindScore(original, guess) {
    const n = original.length;
    let score = 0;
    const left = { R: 0, Y: 0, G: 0, B: 0 }; // free colours in the original
    for (let i = 0; i < n; i++) {
        if (original[i] === guess[i]) score += 2;
        else left[original[i]]++;
    }
    for (let j = 0; j < n; j++) {
        if (original[j] === guess[j]) continue;
        const want = guess[j];
        const free = left[want];
        if (free > 0) {
            score++;
            left[want]--;
        }
    }
    return score;
}
