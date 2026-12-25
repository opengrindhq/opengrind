def find_permutation(s: str) -> list[int]:
    n = len(s) + 1
    result: list[int] = []
    held: list[int] = []
    for i in range(n):
        number = i + 1
        held.append(number)
        if i == n - 1 or s[i] == "I":
            # Wrong on purpose: the held numbers are written in the order they came, oldest first.
            result.extend(held)
            held = []
    return result
