function maxConsecutiveAnswers(answerKey, k) {
    const n = answerKey.length;
    let best = 0;
    for (let start = 0; start < n; start++) {
        let t = 0, f = 0;
        for (let end = start; end < n; end++) {
            if (answerKey[end] === "T") t++;
            else f++;
            const changes = Math.min(t, f);  // turn the letter there is less of into the other
            if (changes > k) break;
            const length = end - start + 1;
            best = Math.max(best, length);
        }
    }
    return best;
}
