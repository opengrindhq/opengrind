def cycle_start(head):
    seen, n = set(), head
    while n and n not in seen:
        seen.add(n)
        n = n.next
    return n
