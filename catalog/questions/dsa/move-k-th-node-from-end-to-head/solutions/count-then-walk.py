def move_kth_from_end(head: ListNode, k: int) -> ListNode:
    node = head
    length = 0
    while node is not None:
        length += 1
        node = node.next
    front = length - k  # how many nodes stand in front of the one to move
    if front == 0:  # it is already first
        return head
    prev = head
    place = 1  # prev is this many nodes from the start
    while place < front:
        prev = prev.next
        place += 1
    target = prev.next
    prev.next = target.next
    target.next = head
    head = target
    return head
