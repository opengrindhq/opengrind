def minimum_delete_sum(s1: str, s2: str) -> int:
    # Wrong on purpose: on a mismatch, deletes whichever letter has the smaller code.
    i = j = cost = 0
    while i < len(s1) and j < len(s2):
        if s1[i] == s2[j]:
            i += 1
            j += 1
        elif s1[i] < s2[j]:
            cost += ord(s1[i])
            i += 1
        else:
            cost += ord(s2[j])
            j += 1
    cost += sum(map(ord, s1[i:])) + sum(map(ord, s2[j:]))
    return cost
