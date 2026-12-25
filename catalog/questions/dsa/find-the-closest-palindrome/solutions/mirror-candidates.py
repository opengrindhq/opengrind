def nearest_palindromic(n: str) -> str:
    length = len(n)
    x = int(n)
    half = (length + 1) // 2
    # The largest number with one digit fewer, and the smallest palindrome with one digit more.
    shorter = 10 ** (length - 1) - 1
    longer = 10 ** length + 1
    candidates = [str(shorter), str(longer)]
    prefix = int(n[:half])
    for left in (prefix - 1, prefix, prefix + 1):
        front = str(left)
        if len(front) != half:
            continue
        # On an odd length the middle digit is not copied.
        back = front[:length // 2][::-1]
        mirror = front + back
        candidates.append(mirror)
    nearest = shorter
    for text in candidates:
        candidate = int(text)
        gap = abs(candidate - x)
        best_gap = abs(nearest - x)
        if gap == 0:
            continue
        if gap < best_gap or (gap == best_gap and candidate < nearest):
            nearest = candidate
    return str(nearest)
