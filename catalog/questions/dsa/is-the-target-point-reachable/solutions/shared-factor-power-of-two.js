function isReachable(targetX, targetY) {
    let a = targetX;
    let b = targetY;
    while (b !== 0) {
        const left = a % b;
        a = b;
        b = left;
    }
    const shared = a;
    return (shared & (shared - 1)) === 0;
}
