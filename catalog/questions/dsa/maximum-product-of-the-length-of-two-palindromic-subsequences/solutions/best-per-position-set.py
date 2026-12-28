def max_product(s: str) -> int:
    n = len(s)
    full = (1 << n) - 1
    # best[mask]: the longest palindrome made only from the positions in mask.
    best = [0] * (1 << n)
    for mask in range(1 << n):
        letters = "".join([s[i] for i in range(n) if mask >> i & 1])
        backward = letters[::-1]
        length = len(letters) if letters == backward else 0
        best[mask] = length
    # Pass each value on to every larger set that contains it.
    for i in range(n):
        bit = 1 << i
        for bigger in range(1 << n):
            if bigger & bit:
                smaller = bigger ^ bit
                longest = max(best[bigger], best[smaller])
                best[bigger] = longest
    # The second palindrome must avoid the first one's positions, so pair each set with what is left.
    answer = 0
    for first in range(1 << n):
        rest = full ^ first
        product = best[first] * best[rest]
        answer = max(answer, product)
    return answer
