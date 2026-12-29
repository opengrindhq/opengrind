def insert_at_k(head, value, k):
    values = []
    cur = head
    while cur is not None:
        values.append(cur.val)
        cur = cur.next
    values.insert(k, value)
    rebuilt = None
    for i in range(len(values) - 1, -1, -1):
        rebuilt = ListNode(values[i], rebuilt)
    return rebuilt
