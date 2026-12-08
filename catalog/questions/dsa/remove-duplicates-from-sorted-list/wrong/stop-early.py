def delete_duplicates(head):
    # Wrong on purpose: stops while two nodes remain, so the last pair is never checked.
    node = head
    while node is not None and node.next is not None and node.next.next is not None:
        if node.next.val == node.val:
            node.next = node.next.next
        else:
            node = node.next
    return head
