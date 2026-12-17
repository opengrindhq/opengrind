function mergeTwo(a, b) {
    const dummy = new ListNode(0);
    let tail = dummy;
    while (a !== null && b !== null) {
        if (a.val <= b.val) {
            tail.next = a;
            a = a.next;
        } else {
            tail.next = b;
            b = b.next;
        }
        tail = tail.next;
    }
    tail.next = a !== null ? a : b; // one list is used up: the other is already in order
    return dummy.next;
}

function mergeKLists(lists) {
    let pending = lists.filter((head) => head !== null);
    if (pending.length === 0) return null;
    while (pending.length > 1) {
        const merged = [];
        for (let i = 0; i < pending.length; i += 2) {
            const left = pending[i];
            if (i + 1 < pending.length) {
                const right = pending[i + 1];
                merged.push(mergeTwo(left, right));
            } else {
                merged.push(left); // no partner this round: carry it over
            }
        }
        pending = merged;
    }
    return pending[0];
}
