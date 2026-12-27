def palindromes_up_to(limit: int) -> list[int]:
    found = []
    for half in range(1, 100_000):
        s = str(half)
        for p in (s + s[::-1], s + s[-2::-1]):
            if int(p) <= limit:
                found.append(int(p))
    found.sort()
    return found


def superpalindromes_in_range(left: str, right: str) -> int:
    # Wrong on purpose: the left end is excluded, so a super palindrome equal to it is missed.
    low, high = int(left), int(right)
    count = 0
    for root in palindromes_up_to(10**9):
        square = root * root
        if square > high:
            break
        if square > low and str(square) == str(square)[::-1]:
            count += 1
    return count
