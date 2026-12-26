function mergeInBetween(list1, a, b, list2) {
    // The node before the gap, at position a - 1.
    const lead = a - 1;
    let before = list1;
    for (let step = 1; step <= lead; step++) before = before.next;
    // The first node kept after the gap, at position b + 1.
    const across = b - a + 2;
    let after = before;
    for (let step = 1; step <= across; step++) after = after.next;
    let last = list2;
    while (last.next) last = last.next;
    before.next = list2;
    last.next = after;
    return list1;
}
