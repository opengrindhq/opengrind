function longestContinuousSubstring(s) {
    let best = 0;
    let run = 0;
    for (let i = 0; i < s.length; i++) {
        const step = i > 0 ? s.charCodeAt(i) - s.charCodeAt(i - 1) : 0; // the first letter has none before it
        if (step === 1) {
            run++;
        } else {
            run = 1;
        }
        best = Math.max(best, run);
    }
    return best;
}
