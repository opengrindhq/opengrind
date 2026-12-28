def minimize_concatenated_length(words: list[str]) -> int:
    INF = float("inf")
    # best["ab"]: length of the shortest joined string that starts with a and ends with b.
    best = {words[0][0] + words[0][-1]: len(words[0])}
    for word in words[1:]:
        f, l, m = word[0], word[-1], len(word)
        before, best = best, {}
        for ends, cost in before.items():
            first, last = ends[0], ends[1]

            # The word goes on the right: the string keeps its first letter and ends with the word's last.
            right_ends = first + l
            right_shared = int(last == f)
            right = cost + m - right_shared
            right_held = best.get(right_ends, INF)
            best[right_ends] = min(right_held, right)

            # The word goes on the left: the string starts with the word's first letter and keeps its last.
            left_ends = f + last
            left_shared = int(l == first)
            left = cost + m - left_shared
            left_held = best.get(left_ends, INF)
            best[left_ends] = min(left_held, left)
    return min(best.values())
