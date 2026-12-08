function mergeNodes(head) {
    let opener = head;  // the zero that starts the group being summed
    let total = 0;
    let cur = head.next;
    while (cur) {
        if (cur.val === 0) {
            opener.val = total;  // this node now holds the group's sum
            total = 0;
            if (!cur.next) {  // the final zero is dropped
                opener.next = null;
                break;
            }
            opener.next = cur;
            opener = cur;
        } else {
            total += cur.val;
        }
        cur = cur.next;
    }
    return head;
}
