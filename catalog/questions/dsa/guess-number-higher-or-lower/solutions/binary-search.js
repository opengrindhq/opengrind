function guessNumber(n) {
    let lo = 1, hi = n;
    for (;;) {
        const mid = lo + Math.floor((hi - lo) / 2);
        const reply = guess(mid);
        if (reply === 0) return mid;
        if (reply < 0) hi = mid - 1;
        else lo = mid + 1;
    }
}
