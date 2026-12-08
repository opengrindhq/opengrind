def delete_duplicates(head):
    # Wrong on purpose: the head is never dropped, so a head that repeats keeps its first copy.
    prev, node = head, head
    while node is not None:
        if node.next is not None and node.next.val == node.val:
            value = node.val
            while node is not None and node.val == value:
                node = node.next
            prev.next = node
        else:
            prev = node
            node = node.next
    return head
