function countSplits(a, b, c) {
    const total = b + c - a;
    const low = total < 0 ? 0 : Math.floor(total / 2) + 1;
    return Math.max(0, c - low + 1);
}
