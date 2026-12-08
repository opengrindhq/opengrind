function smallestK(n) {
    if (((n + 1) & n) !== 0) return -1;
    return (n + 1) / 2;
}
