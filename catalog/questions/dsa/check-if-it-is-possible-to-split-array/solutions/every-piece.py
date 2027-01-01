def can_split_array(nums: list[int], m: int) -> bool:
    n = len(nums)
    # works[left][right]: the piece nums[left..right] may exist and can be cut down to single values.
    works = [[False] * n for _ in range(n)]
    for i in range(n):
        works[i][i] = True

    for length in range(2, n + 1):
        for left in range(n - length + 1):
            right = left + length - 1
            piece_sum = sum(nums[left:right + 1])
            # Only the whole list, which no cut made, may fall short of m.
            if piece_sum < m and length < n:
                continue
            for cut in range(left, right):
                if works[left][cut] and works[cut + 1][right]:
                    works[left][right] = True
                    break
    return works[0][n - 1]
