function maxConsecutive(bottom, top, special) {
    const floors = [...special].sort((a, b) => a - b);
    floors.push(top + 1);
    let best = 0, prev = bottom - 1;
    for (const cur of floors) {
        best = Math.max(best, cur - prev - 1);
        prev = cur;
    }
    return best;
}
