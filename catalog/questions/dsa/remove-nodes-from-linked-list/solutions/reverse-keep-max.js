function removeNodes(head) {
    // Reverse the list, so the walk starts at the end.
    let prev = null;
    while (head !== null) {
        const next = head.next;
        head.next = prev;
        prev = head;
        head = next;
    }
    // Walk from the end, keeping each node that is at least the largest value seen so far.
    let kept = null;
    let best = 0;
    while (prev !== null) {
        const next = prev.next;
        if (prev.val >= best) {
            best = prev.val;
            prev.next = kept;
            kept = prev;
        }
        prev = next;
    }
    return kept;
}
