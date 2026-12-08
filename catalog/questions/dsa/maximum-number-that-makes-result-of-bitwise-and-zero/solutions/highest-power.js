function largestZeroStart(n) {
    let top = 1;
    while (top * 2 <= n) {
        top *= 2;
    }
    return top - 1;
}
