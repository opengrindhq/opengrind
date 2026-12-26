def multiply_lists(first: ListNode, second: ListNode) -> ListNode:
    a, b = [], []
    while first:
        a.append(first.val)
        first = first.next
    while second:
        b.append(second.val)
        second = second.next
    n, m = len(a), len(b)
    # columns[place] adds up every product that belongs `place` places from the right.
    columns = [0] * (n + m)
    for i in range(n):
        for j in range(m):
            p, q = n - 1 - i, m - 1 - j
            place = p + q
            product = a[i] * b[j]
            columns[place] += product
    digits = [0] * (n + m)
    carry = 0
    for k in range(n + m):
        total = columns[k] + carry
        digits[k] = total % 10
        carry = total // 10
    top = n + m - 1
    while top > 0 and digits[top] == 0:
        top -= 1
    head = None
    for k in range(top + 1):
        head = ListNode(digits[k], head)
    return head
