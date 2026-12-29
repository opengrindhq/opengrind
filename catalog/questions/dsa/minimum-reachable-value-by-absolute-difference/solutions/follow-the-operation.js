function minReachable(a, b) {
    // The operation adds |b| to a, so a never goes below its start.
    if (b <= 0) return a;
    let smallest = a;
    let before = -1;  // a's value one operation ago; -1 is never a real value
    while (true) {
        const after = Math.abs(a - b);
        smallest = Math.min(smallest, after);
        // Back where we were one operation ago: only these two values from now on.
        if (after === before) return smallest;
        before = a;
        a = after;
    }
}
