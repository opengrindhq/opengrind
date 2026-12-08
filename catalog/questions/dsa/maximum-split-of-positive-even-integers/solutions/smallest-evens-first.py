def maximum_even_split(final_sum):
    if final_sum % 2:
        return []
    parts = []
    even = 2
    remaining = final_sum
    # Take the next even number while the rest stays bigger than it; the last part takes whatever is left.
    while remaining > 2 * even:
        parts.append(even)
        remaining -= even
        even += 2
    parts.append(remaining)
    return parts
