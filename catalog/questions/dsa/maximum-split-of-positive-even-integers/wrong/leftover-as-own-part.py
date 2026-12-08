def maximum_even_split(final_sum):
    if final_sum % 2:
        return []
    parts = []
    even = 2
    remaining = final_sum
    while remaining >= even:
        parts.append(even)
        remaining -= even
        even += 2
    if remaining:
        parts.append(remaining)
    return parts
