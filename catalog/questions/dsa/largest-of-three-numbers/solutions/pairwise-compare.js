function largestOfThree(a, b, c) {
    let best = a;
    if (b > best) best = b;
    if (c > best) best = c;
    return best;
}
