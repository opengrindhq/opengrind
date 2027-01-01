from bisect import bisect_left, bisect_right


def count_suitable_sweets(sweet: list[int], expiry: list[int], queries: list[list[int]]) -> list[int]:
    n = len(sweet)
    expiry_sorted = sorted(expiry)
    tree = [0] * (n + 1)  # tree[i]: how many added sweets block i holds; block 0 is not used
    by_sweet = sorted(range(n), key=lambda i: sweet[i], reverse=True)
    query_order = sorted(range(len(queries)), key=lambda j: queries[j][0], reverse=True)
    answers = [0] * len(queries)
    added = 0
    p = 0
    for j in query_order:
        x, y = queries[j]
        while p < n and sweet[by_sweet[p]] >= x:
            i = bisect_left(expiry_sorted, expiry[by_sweet[p]]) + 1
            while i <= n:
                tree[i] += 1
                i += i & -i
            added += 1
            p += 1
        up_to = bisect_right(expiry_sorted, y)  # how many places hold an expiry at or below y
        at_or_below = 0
        i = up_to
        while i > 0:
            at_or_below += tree[i]
            i -= i & -i
        answers[j] = added - at_or_below
    return answers
