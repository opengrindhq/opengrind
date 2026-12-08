function removeDuplicates(head) {
    for (let cur = head; cur; cur = cur.next) {
        let prev = cur;
        for (let run = cur.next; run; run = run.next) {
            if (run.val === cur.val) {
                prev.next = run.next;
            } else {
                prev = run;
            }
        }
    }
    return head;
}
