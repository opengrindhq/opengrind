function minCuts(days) {
    let pieces = 0;
    let top = 0;  // the pieces so far can pay every day from 1 to top
    while (top < days) {
        const size = Math.min(top + 1, days - top);  // the largest useful piece, or all that is left
        top += size;
        pieces++;
    }
    return pieces - 1;
}
