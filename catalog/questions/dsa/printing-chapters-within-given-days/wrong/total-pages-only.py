def can_print_all(chapters: list[int], limit: int, days: int) -> bool:
    # Wrong on purpose: treats the pages as one pile, ignoring the order and the no-split rule.
    return sum(chapters) <= limit * days
