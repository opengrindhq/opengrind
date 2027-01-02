def longest_decomposition(text: str) -> int:
    left, right = 0, len(text)  # the letters from left up to, not including, right are still uncut
    size = 1
    count = 0
    while left < right:
        if size > (right - left) // 2:
            middle = text[left:right]  # no two ends match, so this is one piece
            count += 1
            break
        first = text[left:left + size]
        last = text[right - size:right]
        if first == last:
            count += 2
            left += size
            right -= size
            size = 1
        else:
            size += 1
    return count
