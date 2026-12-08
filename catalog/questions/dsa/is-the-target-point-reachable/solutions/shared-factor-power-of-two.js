function isReachable(targetX, targetY) {
    let a = targetX;
    let b = targetY;
    while (b !== 0) {
        const next = a % b;
        a = b;
        b = next;
    }
    return (a & (a - 1)) === 0;
}
