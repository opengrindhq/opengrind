def get_smallest_string(n: int, k: int) -> str:
    result = []
    remaining = k
    for position in range(n):
        # The later letters can hold any total from left (all 'a') to most (all 'z').
        left = n - position - 1
        most = 26 * left
        # Take the smallest letter that leaves a total they can hold.
        for code in range(1, 27):
            rest = remaining - code
            if left <= rest <= most:
                result.append(chr(ord("a") + code - 1))
                remaining = rest
                break
    return "".join(result)
