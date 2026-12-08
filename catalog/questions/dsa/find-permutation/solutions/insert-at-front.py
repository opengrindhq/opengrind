def find_permutation(s: str) -> list[int]:
    n = len(s) + 1
    result: list[int] = []
    held: list[int] = []
    for i in range(n):
        # Newest number goes to the front, so the held run already reads from the top down.
        held.insert(0, i + 1)
        if i == n - 1 or s[i] == "I":
            result.extend(held)
            held = []
    return result
