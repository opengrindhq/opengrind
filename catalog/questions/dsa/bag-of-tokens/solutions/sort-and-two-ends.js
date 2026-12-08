function bagOfTokensScore(tokens, power) {
    const sorted = [...tokens].sort((a, b) => a - b);
    let low = 0;
    let high = sorted.length - 1;
    let score = 0;
    let best = 0;
    while (low <= high) {
        if (power >= sorted[low]) {
            power -= sorted[low];
            low++;
            score++;
            best = Math.max(best, score);
        } else if (score > 0 && low < high) {
            power += sorted[high];
            high--;
            score--;
        } else {
            break;
        }
    }
    return best;
}
