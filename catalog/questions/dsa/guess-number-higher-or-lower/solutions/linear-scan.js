function guessNumber(n) {
    for (let num = 1; num <= n; num++) {
        const reply = guess(num);
        if (reply === 0) return num;
    }
    return -1;  // never reached: the secret is from 1 to n
}
