function maxConsecutive(bottom, top, special) {
    const floors = [...special].sort((a, b) => a - b);
    floors.push(top + 1);
    let best = 0, prev = bottom - 1;
    for (const cur of floors) {
        const plain = cur - prev - 1;
        best = Math.max(best, plain);
        prev = cur;
    }
    return best;
}
