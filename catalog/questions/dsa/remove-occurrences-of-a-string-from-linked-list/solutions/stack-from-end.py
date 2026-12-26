def remove_occurrences(head, pattern):
    letters = []
    node = head
    while node is not None:
        letters.append(node.val)
        node = node.next
    k = len(pattern)
    kept = []
    for letter in reversed(letters):
        kept.append(letter)
        # The newest k letters (or all, if fewer), newest first, so they read in list order.
        top = kept[-k:][::-1]
        if top == pattern:
            del kept[-k:]
    result = None
    for letter in kept:
        result = ListNode(letter, result)
    return result
