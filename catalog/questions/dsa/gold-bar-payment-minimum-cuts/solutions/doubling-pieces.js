function minCuts(days) {
    let pieces = 0;
    let top = 0;
    while (top < days) {
        top = 2 * top + 1;
        pieces++;
    }
    return pieces - 1;
}
