def find_permutation(s: str) -> list[int]:
    n = len(s) + 1
    result: list[int] = []
    held: list[int] = []
    for i in range(n):
        held.append(i + 1)
        if i == n - 1 or s[i] == "I":
            # Wrong on purpose: the held run is written out in its original order, not reversed.
            result.extend(held)
            held = []
    return result
