def max_score(nums: list[int]) -> int:
    def explore(rest, taken):
        # The best final score from here, with `rest` still standing and `taken` already removed.
        if len(rest) <= 2:
            final = sum(taken)
            return final
        best = None
        last = len(rest) - 1
        for i, j in ((0, 1), (last - 1, last), (0, last)):
            first, second = rest[i], rest[j]
            kept = rest[:i] + rest[i + 1:j] + rest[j + 1:]
            reached = explore(kept, taken + [first, second])
            if best is None or reached > best:
                best = reached
        return best

    answer = explore(nums, [])
    return answer
