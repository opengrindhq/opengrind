def max_subarrays(nums: list[int]) -> int:
    count = 0
    current = -1  # all bits set: the AND of an empty piece
    for x in nums:
        current &= x
        if current == 0:
            count += 1
            current = -1
    # Without any zero-score piece, the whole array's AND is not zero and one piece is the answer.
    # Otherwise the unfinished tail joins the last closed piece, whose score stays 0.
    return max(count, 1)
