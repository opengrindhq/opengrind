def find_permutation(s: str) -> list[int]:
    n = len(s) + 1
    result: list[int] = []
    held: list[int] = []
    for i in range(n):
        held.append(i + 1)
        # A rise, or the end of the pattern, releases everything held so far, last one first.
        if i == n - 1 or s[i] == "I":
            while held:
                result.append(held.pop())
    return result
