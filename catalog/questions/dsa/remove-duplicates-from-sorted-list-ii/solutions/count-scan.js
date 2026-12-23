/**
 * @param {ListNode} head
 * @return {ListNode}
 */
function deleteDuplicates(head) {
    const values = [];
    let node = head;
    while (node !== null) {
        values.push(node.val);
        node = node.next;
    }

    const dummy = { val: 0, next: head };
    let prev = dummy;
    node = head;
    while (node !== null) {
        let count = 0; // reads the whole list again
        for (const value of values) {
            if (value === node.val) count++;
        }
        if (count > 1) {
            prev.next = node.next;
        } else {
            prev = node;
        }
        node = node.next;
    }
    return dummy.next;
}
