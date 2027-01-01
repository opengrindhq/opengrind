function mastermindScore(original, guess) {
    const n = original.length;
    let score = 0;
    const used = new Array(n).fill(false); // original positions that already gave 1 point
    for (let i = 0; i < n; i++) {
        let point = 0;
        let partner = -1; // the original position that guess[i] pairs with
        if (original[i] === guess[i]) {
            point = 2;
        } else {
            for (let j = 0; j < n && partner === -1; j++) {
                if (!used[j] && original[j] !== guess[j] && original[j] === guess[i]) {
                    partner = j;
                    used[j] = true;
                    point = 1;
                }
            }
        }
        score += point;
    }
    return score;
}
