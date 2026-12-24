def remove_elements(head, val):
    if head is None:
        return None
    rest = remove_elements(head.next, val)
    head.next = rest
    result = rest if head.val == val else head
    return result
