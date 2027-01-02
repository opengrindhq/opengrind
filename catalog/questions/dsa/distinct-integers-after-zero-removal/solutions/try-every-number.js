function distinctAfterZeroRemoval(n) {
    const seen = new Set();
    for (let x = 1; x <= n; x++) {
        const result = Number(String(x).replaceAll("0", ""));
        seen.add(result);
    }
    return seen.size;
}
