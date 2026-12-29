function minSwaps(a, b) {
    const now = b.slice();
    let swaps = 0;
    for (let i = 0; i < a.length; i++) {
        if (now[i] !== a[i]) {
            const j = now.indexOf(a[i], i);
            [now[i], now[j]] = [now[j], now[i]];
            swaps++;
        }
    }
    return swaps;
}
