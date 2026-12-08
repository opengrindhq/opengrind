def min_patches(nums, n):
    # Wrong on purpose: the list is never used; the range just doubles from 1 until it passes n.
    missing, patches = 1, 0
    while missing <= n:
        missing += missing
        patches += 1
    return patches
