def count_triplets(head, x):
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    count = 0
    n = len(values)
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                if values[i] + values[j] + values[k] == x:
                    count += 1
    return count
