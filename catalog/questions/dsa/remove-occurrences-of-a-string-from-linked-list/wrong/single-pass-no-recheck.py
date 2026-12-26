def remove_occurrences(head, pattern):
    # Wrong on purpose: compares only letters that were neighbours in the original list.
    letters = []
    node = head
    while node is not None:
        letters.append(node.val)
        node = node.next
    k = len(pattern)
    target = list(pattern)
    kept = []
    i = len(letters) - 1
    while i >= 0:
        if i - k + 1 >= 0 and letters[i - k + 1:i + 1] == target:
            i -= k
        else:
            kept.append(letters[i])
            i -= 1
    result = None
    for letter in kept:
        result = ListNode(letter, result)
    return result
