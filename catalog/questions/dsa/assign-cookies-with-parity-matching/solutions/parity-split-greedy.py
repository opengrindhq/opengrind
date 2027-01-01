def max_matched(g: list[int], s: list[int]) -> int:
    # Place 0 holds the even ones, place 1 the odd ones, each from smallest to largest.
    kids = [[], []]
    cookies = [[], []]
    for need in sorted(g):
        kids[need % 2].append(need)
    for size in sorted(s):
        cookies[size % 2].append(size)

    fed = [0, 0]
    for parity in (0, 1):
        for size in cookies[parity]:
            if fed[parity] == len(kids[parity]):
                break  # every child in this group has a cookie
            need = kids[parity][fed[parity]]  # the waiting child who needs least
            if size >= need:
                fed[parity] += 1
    return fed[0] + fed[1]
