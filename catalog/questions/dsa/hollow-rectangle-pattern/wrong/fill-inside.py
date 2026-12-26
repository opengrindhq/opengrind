def hollow_rectangle(height: int, breadth: int) -> list[str]:
    # Wrong on purpose: every row is a full row, so the inside is filled with stars too.
    return ["*" * breadth for _ in range(height)]
