def max_subarrays(nums: list[int]) -> int:
    count = 0
    current = -1  # all bits set: the AND of an empty piece
    for x in nums:
        score = current & x  # what the open piece scores once x joins it
        if score == 0:
            count += 1
            current = -1
        else:
            current = score
    # Without any zero-score piece, the whole array's AND is not zero and one piece is the answer.
    # Otherwise the unfinished tail joins the last closed piece, whose score stays 0.
    return max(count, 1)
