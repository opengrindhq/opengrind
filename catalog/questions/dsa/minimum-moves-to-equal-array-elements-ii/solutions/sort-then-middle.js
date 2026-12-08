function minMoves2(nums) {
    const ordered = [...nums].sort((a, b) => a - b);
    const target = ordered[Math.floor(ordered.length / 2)];
    let total = 0;
    for (const x of ordered) total += Math.abs(x - target);
    return total;
}
