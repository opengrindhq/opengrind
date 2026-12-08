def add_halves(head: ListNode) -> ListNode:
    # Wrong on purpose: correct digits, but zeros at the top of the answer are kept.
    digits = []
    node = head
    while node is not None:
        digits.append(node.val)
        node = node.next
    n = len(digits)
    first = (n + 1) // 2
    i, j, carry = first - 1, n - 1, 0
    out = []
    while i >= 0 or j >= first or carry:
        total = carry
        if i >= 0:
            total += digits[i]
            i -= 1
        if j >= first:
            total += digits[j]
            j -= 1
        out.append(total % 10)
        carry = total // 10
    if not out:
        out.append(0)
    result = None
    for d in out:
        result = ListNode(d, result)
    return result
