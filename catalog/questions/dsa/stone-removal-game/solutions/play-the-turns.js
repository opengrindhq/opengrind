function canAliceWin(n) {
    let need = 10;
    let bobToMove = false;
    while (need > 0 && n >= need) {
        n -= need;
        need--;
        bobToMove = !bobToMove;
    }
    return bobToMove;
}
