function removeDuplicates(head) {
    let cur = head;
    while (cur) {
        let runner = cur;
        while (runner.next) {
            if (runner.next.val === cur.val) {
                runner.next = runner.next.next;
            } else {
                runner = runner.next;
            }
        }
        cur = cur.next;
    }
    return head;
}
