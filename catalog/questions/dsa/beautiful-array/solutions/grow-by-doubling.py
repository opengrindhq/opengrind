def beautiful_array(n: int) -> list[int]:
    arr = [1]
    while len(arr) < n:
        # Both copies keep the order of arr, so neither has a number halfway between two others.
        odds = [2 * x - 1 for x in arr]
        evens = [2 * x for x in arr]
        # Halfway between an odd and an even number is never whole, so the two blocks can sit side by side.
        arr = [v for v in odds + evens if v <= n]
    return arr
