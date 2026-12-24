function bagOfTokensScore(tokens, power) {
    const ordered = [...tokens].sort((a, b) => a - b);
    let low = 0;
    let high = ordered.length - 1;
    let score = 0;
    let best = 0;
    while (low <= high) {
        const cheapest = ordered[low];
        const dearest = ordered[high];
        if (power >= cheapest) {
            power -= cheapest;
            low++;
            score++;
            best = Math.max(best, score);
        } else if (score > 0 && low < high) {
            // dearest is at least cheapest, so the next pass buys this point back.
            power += dearest;
            high--;
            score--;
        } else {
            break;
        }
    }
    return best;
}
