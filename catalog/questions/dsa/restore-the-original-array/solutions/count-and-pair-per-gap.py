def recover_array(nums: list[int]) -> list[int]:
    values = sorted(nums)
    lowest = values[0]
    distinct = sorted(set(values))
    for high in distinct:
        gap = high - lowest
        if gap <= 0 or gap % 2:
            continue
        k = gap // 2
        counts = {}
        for number in values:
            counts[number] = counts.get(number, 0) + 1
        arr = []
        for value in distinct:
            copies = counts[value]
            if copies == 0:
                continue
            partner = value + 2 * k
            free = counts.get(partner, 0)
            left = free - copies
            if left < 0:
                break
            counts[partner] = left
            counts[value] = 0
            arr.extend([value + k] * copies)
        else:
            return arr
    return []
