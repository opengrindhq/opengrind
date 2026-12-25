import sys


def stone_game_iii(values: list[int]) -> str:
    # One call waits for each pile: far past Python's default limit of 1,000. Raise it if needed, never lower it.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), len(values) + 100))
    n = len(values)
    memo = {}

    def lead(i: int) -> int:
        # The most the player to move from pile i can finish ahead of the other.
        if i == n:
            return 0
        if i in memo:
            return memo[i]
        best = None
        gain = 0
        for take in range(1, 4):
            if i + take > n:
                break
            gain += values[i + take - 1]
            after = i + take  # where the other player starts
            theirs = lead(after)  # how far ahead the other player finishes on the rest
            result = gain - theirs
            if best is None or result > best:
                best = result
        memo[i] = best
        return best

    first = lead(0)
    if first > 0:
        return "Alice"
    if first < 0:
        return "Bob"
    return "Tie"
