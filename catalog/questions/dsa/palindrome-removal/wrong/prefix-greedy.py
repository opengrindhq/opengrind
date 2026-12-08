def min_moves(arr: list[int]) -> int:
    # Wrong on purpose: always remove the longest palindrome that starts at the front.
    moves = 0
    while arr:
        for end in range(len(arr), 0, -1):
            if arr[:end] == arr[:end][::-1]:
                break
        arr = arr[end:]
        moves += 1
    return moves
