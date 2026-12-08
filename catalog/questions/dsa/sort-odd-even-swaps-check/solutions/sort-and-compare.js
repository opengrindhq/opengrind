function canSortByParitySwaps(arr) {
    const target = [...arr].sort((a, b) => a - b);
    for (let parity = 0; parity < 2; parity++) {
        const a = arr.filter(x => x % 2 === parity);
        const b = target.filter(x => x % 2 === parity);
        if (a.some((x, i) => x !== b[i])) return 0;
    }
    return 1;
}
