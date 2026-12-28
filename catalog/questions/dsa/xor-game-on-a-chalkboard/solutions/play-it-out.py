def xor_game(nums: list[int]) -> bool:
    def mover_wins(board):
        total = 0
        for x in board:
            total ^= x
        if total == 0:
            result = True
            return result
        for i in range(len(board)):
            rest = board[:i] + board[i + 1 :]
            other_wins = mover_wins(rest)
            if not other_wins:
                result = True
                return result
        result = False
        return result

    return mover_wins(nums)
