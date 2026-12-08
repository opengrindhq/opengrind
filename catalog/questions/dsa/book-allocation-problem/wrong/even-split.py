def book_allocation(pages: list[int], students: int) -> int:
    # Wrong on purpose: shares the total pages out evenly, ignoring that a book can't be cut.
    if students > len(pages):
        return -1
    total = sum(pages)
    return -(-total // students)
