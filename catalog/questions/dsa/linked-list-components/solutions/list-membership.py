def num_components(head, nums):
    components = 0
    in_run = False
    node = head
    while node is not None:
        if node.val in nums:
            if not in_run:
                components += 1
            in_run = True
        else:
            in_run = False
        node = node.next
    return components
