def delete_duplicates(head):
    dummy = ListNode(0, head)
    prev, node = dummy, head
    while node is not None:
        if node.next is not None and node.next.val == node.val:
            # Step past the whole run of equal values, so none of its copies is kept.
            value = node.val
            while node is not None and node.val == value:
                node = node.next
            prev.next = node
        else:
            prev = node
            node = node.next
    return dummy.next
