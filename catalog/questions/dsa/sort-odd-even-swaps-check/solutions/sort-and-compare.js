function canSortByParitySwaps(arr) {
    const target = [...arr].sort((a, b) => a - b);
    for (let parity = 0; parity < 2; parity++) {
        const kept = arr.filter(x => x % 2 === parity);
        const wanted = target.filter(x => x % 2 === parity);
        if (kept.some((x, i) => x !== wanted[i])) return 0;
    }
    return 1;
}
