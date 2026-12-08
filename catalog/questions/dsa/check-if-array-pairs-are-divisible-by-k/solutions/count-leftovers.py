def can_arrange(arr: list[int], k: int) -> bool:
    count = [0] * k
    for x in arr:
        count[x % k] += 1
    for r in range(k):
        partner = (k - r) % k
        if partner == r:
            # This group can only pair with itself, so it must split evenly.
            if count[r] % 2:
                return False
        elif count[r] != count[partner]:
            return False
    return True
