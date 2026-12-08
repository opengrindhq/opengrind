def verify_preorder(preorder: list[int]) -> bool:
    # Each job is (start, end, low, high): the listing from start to end must be a tree whose values sit in (low, high).
    jobs = [(0, len(preorder), 0, float("inf"))]
    while jobs:
        start, end, low, high = jobs.pop()
        if start >= end:
            continue
        root = preorder[start]
        if not low < root < high:
            return False
        split = start + 1
        while split < end and preorder[split] < root:
            split += 1
        for k in range(start + 1, split):
            if not low < preorder[k] < root:
                return False
        for k in range(split, end):
            if not root < preorder[k] < high:
                return False
        jobs.append((start + 1, split, low, root))
        jobs.append((split, end, root, high))
    return True
