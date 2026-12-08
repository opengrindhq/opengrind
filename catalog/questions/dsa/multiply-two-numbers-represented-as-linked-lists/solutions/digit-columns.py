def multiply_lists(first: ListNode, second: ListNode) -> ListNode:
    a, b = [], []
    while first:
        a.append(first.val)
        first = first.next
    while second:
        b.append(second.val)
        second = second.next
    n, m = len(a), len(b)
    # cells[place] collects every pair whose digits sit `place` places from the right.
    cells = [0] * (n + m)
    for i in range(n):
        for j in range(m):
            cells[(n - 1 - i) + (m - 1 - j)] += a[i] * b[j]
    carry = 0
    for place in range(n + m):
        total = cells[place] + carry
        cells[place] = total % 10
        carry = total // 10
    top = n + m - 1
    while top > 0 and cells[top] == 0:
        top -= 1
    head = None
    for place in range(top + 1):
        head = ListNode(cells[place], head)
    return head
