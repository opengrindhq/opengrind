function cycleStart(head) {
    const seen = new Set();
    let n = head;
    while (n && !seen.has(n)) {
        seen.add(n);
        n = n.next;
    }
    return n;
}
