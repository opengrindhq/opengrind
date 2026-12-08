def merge_two_lists(list1, list2):
    values = []
    node = list1
    while node is not None:
        values.append(node.val)
        node = node.next
    node = list2
    while node is not None:
        values.append(node.val)
        node = node.next
    values.sort()
    head = None
    for v in reversed(values):
        head = ListNode(v, head)
    return head
