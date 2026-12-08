function commonOddThenEven(list1, list2) {
    const kept = [];
    let a = list1, b = list2;
    while (a && b) {
        if (a.val === b.val) {
            kept.push(a.val);
            a = a.next;
            b = b.next;
        } else if (a.val < b.val) {
            a = a.next;
        } else {
            b = b.next;
        }
    }
    const dummy = new ListNode(0);
    let tail = dummy;
    for (const want of [1, 0]) {
        for (const v of kept) {
            if (v % 2 === want) {
                tail.next = new ListNode(v);
                tail = tail.next;
            }
        }
    }
    return dummy.next;
}
