def min_insertions(s):
    insertions = 0
    opens = 0  # opening brackets still waiting for their pair
    i = 0
    n = len(s)
    while i < n:
        cost = 0  # insertions this piece needs
        if s[i] == "(":
            opens += 1
            i += 1
        elif i + 1 < n and s[i + 1] == ")":
            # A full pair: it closes a waiting bracket, or needs one inserted in front.
            if opens:
                opens -= 1
            else:
                cost = 1
            i += 2
        else:
            # A lone closing bracket: one insertion completes it if a bracket is waiting,
            # otherwise it needs an opening bracket and a closing bracket.
            if opens:
                opens -= 1
                cost = 1
            else:
                cost = 2
            i += 1
        insertions += cost
    return insertions + 2 * opens
