function guessNumber(n) {
    let lo = 1, hi = n;
    for (;;) {
        const mid = lo + Math.floor((hi - lo) / 2);
        const r = guess(mid);
        if (r === 0) return mid;
        if (r < 0) hi = mid - 1;
        else lo = mid + 1;
    }
}
