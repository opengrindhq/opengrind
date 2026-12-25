function pickGifts(gifts, k) {
    const piles = [...gifts];
    for (let second = 0; second < k; second++) {
        let pick = 0;
        for (let i = 1; i < piles.length; i++) {
            if (piles[i] > piles[pick]) pick = i;  // a tie keeps the earlier pile; either gives the same total
        }
        const before = piles[pick];
        const after = Math.floor(Math.sqrt(before));
        piles[pick] = after;
    }
    const total = piles.reduce((a, b) => a + b, 0);
    return total;
}
