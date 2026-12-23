def is_palindrome(head: ListNode | None) -> bool:
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    left, right = 0, len(values) - 1
    while left < right:
        front, back = values[left], values[right]
        if front != back:
            return False
        left += 1
        right -= 1
    return True
