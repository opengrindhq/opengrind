def reverse_between(head, left, right):
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    values[left - 1:right] = values[left - 1:right][::-1]
    dummy = ListNode(0)
    tail = dummy
    for value in values:
        tail.next = ListNode(value)
        tail = tail.next
    return dummy.next
