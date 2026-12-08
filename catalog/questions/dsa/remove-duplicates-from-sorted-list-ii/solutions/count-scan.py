def delete_duplicates(head):
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next

    dummy = ListNode(0, head)
    prev, node = dummy, head
    while node is not None:
        if values.count(node.val) > 1:
            prev.next = node.next
        else:
            prev = node
        node = node.next
    return dummy.next
