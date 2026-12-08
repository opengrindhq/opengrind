function maxConsecutiveAnswers(answerKey, k) {
    let t = 0, f = 0, left = 0, best = 0;
    for (let right = 0; right < answerKey.length; right++) {
        if (answerKey[right] === "T") t++;
        else f++;
        while (Math.min(t, f) > k) {
            if (answerKey[left] === "T") t--;
            else f--;
            left++;
        }
        best = Math.max(best, right - left + 1);
    }
    return best;
}
