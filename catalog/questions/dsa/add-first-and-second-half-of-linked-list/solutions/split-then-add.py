def add_halves(head: ListNode) -> ListNode:
    digits = []
    node = head
    while node is not None:
        digits.append(node.val)
        node = node.next
    n = len(digits)
    split = (n + 1) // 2
    i, j, carry = split - 1, n - 1, 0
    out = []
    while i >= 0 or j >= split or carry:
        first, second = 0, 0
        if i >= 0:
            first = digits[i]
            i -= 1
        if j >= split:
            second = digits[j]
            j -= 1
        total = first + second + carry
        digit = total % 10
        out.append(digit)
        carry = total // 10
    while len(out) > 1 and out[-1] == 0:
        out.pop()
    if not out:
        out.append(0)
    result = None
    for digit in out:
        result = ListNode(digit, result)
    return result
