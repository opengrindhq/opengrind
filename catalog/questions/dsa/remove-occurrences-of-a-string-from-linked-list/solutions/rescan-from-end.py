def remove_occurrences(head, pattern):
    letters = []
    node = head
    while node is not None:
        letters.append(node.val)
        node = node.next
    k = len(pattern)
    target = list(pattern)
    while True:
        found = -1
        for i in range(len(letters) - k, -1, -1):
            if letters[i:i + k] == target:
                found = i
                break
        if found < 0:
            break
        del letters[found:found + k]
    result = None
    for letter in reversed(letters):
        result = ListNode(letter, result)
    return result
