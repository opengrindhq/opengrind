def find_permutation(s: str) -> list[int]:
    n = len(s) + 1
    result: list[int] = []
    held: list[int] = []
    for i in range(n):
        number = i + 1
        held.append(number)
        # A rise, or the end of the pattern, empties the pile: the newest number comes off first.
        if i == n - 1 or s[i] == "I":
            while held:
                result.append(held.pop())
    return result
