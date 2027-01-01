function candiesLeft(n, k) {
    let left = n;
    let taken = 0;
    while (taken < k) {
        if (left < 1) return -1;
        left -= 1;
        taken += 1;
    }
    return left;
}
