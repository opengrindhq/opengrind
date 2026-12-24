def remove_boxes(boxes):
    memo = {}

    def solve(left, right, carried):
        # The highest score for boxes left..right, with `carried` boxes of boxes[left]'s colour joined in front.
        if left > right:
            return 0
        while left < right and boxes[left + 1] == boxes[left]:
            left += 1
            carried += 1
        key = (left, right, carried)
        if key in memo:
            return memo[key]
        # The front block goes now.
        block = carried + 1
        score = block * block
        rest = solve(left + 1, right, 0)
        alone = score + rest
        best = alone
        # Or it waits for a later box of its colour, and everything between is cleared first.
        for mid in range(left + 1, right + 1):
            if boxes[mid] == boxes[left]:
                between = solve(left + 1, mid - 1, 0)
                joined = solve(mid, right, block)
                together = between + joined
                best = max(best, together)
        memo[key] = best
        return best

    answer = solve(0, len(boxes) - 1, 0)
    return answer
