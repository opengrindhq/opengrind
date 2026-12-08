function mergeInBetween(list1, a, b, list2) {
    // The node before the gap, at position a - 1.
    let before = list1;
    for (let i = 0; i < a - 1; i++) before = before.next;
    // The node after the gap, at position b + 1, is kept.
    let after = before;
    for (let i = 0; i < b - a + 2; i++) after = after.next;
    let last = list2;
    while (last.next) last = last.next;
    before.next = list2;
    last.next = after;
    return list1;
}
