def meet(a, b):
    seen, n = set(), a
    while n:
        seen.add(n)
        n = n.next
    n = b
    while n and n not in seen:
        n = n.next
    return n
