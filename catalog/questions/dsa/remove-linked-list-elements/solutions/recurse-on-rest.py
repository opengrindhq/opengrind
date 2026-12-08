def remove_elements(head, val):
    if head is None:
        return None
    head.next = remove_elements(head.next, val)
    return head.next if head.val == val else head
