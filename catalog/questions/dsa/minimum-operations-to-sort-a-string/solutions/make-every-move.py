MOD = 10**9 + 7


def min_operations_to_sort(s: str) -> int:
    goal = "".join(sorted(s))
    moves = 0
    while s != goal:
        before = s
        i = len(s) - 1
        while s[i] >= s[i - 1]:
            i -= 1  # find the last drop: a letter smaller than the one just before it
        high = s[i - 1]
        j = i
        while j + 1 < len(s) and s[j + 1] < high:
            j += 1  # find the last letter of the stretch that is smaller than high
        low = s[j]
        front = s[: i - 1]
        tail = s[i:j] + high + s[j + 1 :]  # high and low have changed places
        s = front + low + tail[::-1]
        moves += 1
    return moves % MOD
