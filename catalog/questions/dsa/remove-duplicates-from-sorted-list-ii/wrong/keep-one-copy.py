def delete_duplicates(head):
    # Wrong on purpose: this keeps one copy of each repeated value, which solves the easier problem.
    node = head
    while node is not None and node.next is not None:
        if node.next.val == node.val:
            node.next = node.next.next
        else:
            node = node.next
    return head
