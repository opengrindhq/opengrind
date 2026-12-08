def is_symmetric(root):
    # Wrong on purpose: checks each level's present values as a palindrome, ignoring where the gaps fall.
    level = [root]
    while level:
        vals = [n.val for n in level if n]
        if vals != vals[::-1]:
            return False
        nxt = []
        for n in level:
            if n:
                nxt += [n.left, n.right]
        level = nxt
    return True
