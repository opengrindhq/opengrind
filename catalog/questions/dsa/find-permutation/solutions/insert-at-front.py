def find_permutation(s: str) -> list[int]:
    n = len(s) + 1
    result: list[int] = []
    held: list[int] = []
    for i in range(n):
        number = i + 1
        # The newest number goes to the front, so the list always falls. Every held number moves along one place.
        held.insert(0, number)
        if i == n - 1 or s[i] == "I":
            # A rise, or the end of the pattern, lets the list be written from its front.
            for value in held:
                result.append(value)
            held = []
    return result
