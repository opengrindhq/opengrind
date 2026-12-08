def largest_multiple_of_three(digits: list[int]) -> str:
    # Wrong on purpose: only ever drops a single digit, so the two-digit fix is missed.
    count = [0] * 10
    for d in digits:
        count[d] += 1
    need = sum(digits) % 3
    if need:
        for d in range(10):
            if d % 3 == need and count[d]:
                count[d] -= 1
                break
        else:
            return ""
    kept = "".join(str(d) * count[d] for d in range(9, -1, -1))
    if not kept:
        return ""
    return "0" if kept[0] == "0" else kept
