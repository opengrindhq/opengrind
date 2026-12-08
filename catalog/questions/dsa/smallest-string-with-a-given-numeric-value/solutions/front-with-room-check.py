def get_smallest_string(n: int, k: int) -> str:
    result = []
    remaining = k
    for position in range(n):
        left = n - position - 1
        # Take the smallest letter that still leaves a total the rest of the string can reach.
        for code in range(1, 27):
            rest = remaining - code
            if left <= rest <= 26 * left:
                result.append(chr(ord("a") + code - 1))
                remaining = rest
                break
    return "".join(result)
