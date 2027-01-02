def kth_child_gender(n: int, k: int) -> bool:
    # Wrong on purpose: answers from odd or even position alone, and never looks at the parent.
    return k % 2 == 1
