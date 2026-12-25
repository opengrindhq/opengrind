function maxConsecutiveAnswers(answerKey, k) {
    let t = 0, f = 0, left = 0, best = 0;
    for (let right = 0; right < answerKey.length; right++) {
        const ch = answerKey[right];
        if (ch === "T") t++;
        else f++;
        let changes = Math.min(t, f);  // turn the letter there is less of into the other
        while (changes > k) {
            if (answerKey[left] === "T") t--;
            else f--;
            left++;
            changes = Math.min(t, f);
        }
        const length = right - left + 1;
        best = Math.max(best, length);
    }
    return best;
}
