def remove_occurrences(head, pattern):
    # Wrong on purpose: reads the letters from the front instead of from the end.
    letters = []
    node = head
    while node is not None:
        letters.append(node.val)
        node = node.next
    k = len(pattern)
    kept = []
    for letter in letters:
        kept.append(letter)
        top = kept[-k:]
        if top == pattern:
            del kept[-k:]
    result = None
    for letter in reversed(kept):
        result = ListNode(letter, result)
    return result
