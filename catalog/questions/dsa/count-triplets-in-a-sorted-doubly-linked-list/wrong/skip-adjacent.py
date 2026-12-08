def count_triplets(head, x):
    tail = head
    while tail.next is not None:
        tail = tail.next
    count = 0
    first = head
    while first is not None:
        left, right = first.next, tail
        while left is not None and left is not right and right.prev is not left:
            total = first.val + left.val + right.val
            if total == x:
                count += 1
                left = left.next
                right = right.prev
            elif total < x:
                left = left.next
            else:
                right = right.prev
        first = first.next
    return count
