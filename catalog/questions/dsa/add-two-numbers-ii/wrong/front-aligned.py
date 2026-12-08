def add_two_numbers(l1: ListNode, l2: ListNode) -> ListNode:
    # Wrong on purpose: the two numbers are lined up at their first digits, not their last.
    a, b = [], []
    while l1:
        a.append(l1.val)
        l1 = l1.next
    while l2:
        b.append(l2.val)
        l2 = l2.next
    width = max(len(a), len(b))
    a += [0] * (width - len(a))
    b += [0] * (width - len(b))
    sums = [x + y for x, y in zip(a, b)]
    carry = 0
    digits = []
    for total in reversed(sums):
        carry, digit = divmod(total + carry, 10)
        digits.append(digit)
    if carry:
        digits.append(carry)
    head = None
    for digit in digits:
        head = ListNode(digit, head)
    return head
