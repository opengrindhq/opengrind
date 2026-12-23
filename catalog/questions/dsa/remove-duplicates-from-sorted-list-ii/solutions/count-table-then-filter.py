from collections import Counter


def delete_duplicates(head):
    counts = Counter()
    node = head
    while node is not None:
        counts[node.val] += 1
        node = node.next

    dummy = ListNode(0, head)
    prev, node = dummy, head
    while node is not None:
        count = counts[node.val]
        if count > 1:
            prev.next = node.next
        else:
            prev = node
        node = node.next
    return dummy.next
