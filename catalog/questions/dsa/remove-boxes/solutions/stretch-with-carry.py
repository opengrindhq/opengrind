def remove_boxes(boxes):
    memo = {}

    def solve(left, right, carried):
        # Boxes left..right, with `carried` extra boxes of boxes[left]'s colour already joined in front.
        if left > right:
            return 0
        while left < right and boxes[left + 1] == boxes[left]:
            left += 1
            carried += 1
        key = (left, right, carried)
        if key in memo:
            return memo[key]
        best = (carried + 1) ** 2 + solve(left + 1, right, 0)
        for mid in range(left + 1, right + 1):
            if boxes[mid] == boxes[left]:
                best = max(best, solve(left + 1, mid - 1, 0) + solve(mid, right, carried + 1))
        memo[key] = best
        return best

    return solve(0, len(boxes) - 1, 0)
