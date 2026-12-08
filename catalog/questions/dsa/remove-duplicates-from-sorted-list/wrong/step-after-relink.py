def delete_duplicates(head):
    # Wrong on purpose: steps forward right after a relink, so the node that now follows is never compared.
    node = head
    while node is not None and node.next is not None:
        if node.next.val == node.val:
            node.next = node.next.next
        node = node.next
    return head
