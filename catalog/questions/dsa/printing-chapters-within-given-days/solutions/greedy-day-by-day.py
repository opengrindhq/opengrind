def can_print_all(chapters: list[int], limit: int, days: int) -> bool:
    used = 1
    current = 0
    for pages in chapters:
        if pages > limit:
            return False
        if current + pages > limit:
            used += 1
            current = 0
        current += pages
    return used <= days
