function meet(a, b) {
    const seen = new Set();
    let n = a;
    while (n) {
        seen.add(n);
        n = n.next;
    }
    n = b;
    while (n && !seen.has(n)) n = n.next;
    return n;
}
