def critical_blocks(top: str, bottom: str) -> int:
    open_blocks = [(0, c) for c, ch in enumerate(top) if ch == '.']
    open_blocks += [(1, c) for c, ch in enumerate(bottom) if ch == '.']

    def find_groups(closed: tuple[int, int]) -> list[list[tuple[int, int]]]:
        left = set(open_blocks) - {closed}  # open blocks in no group yet
        found = []
        while left:
            group = [left.pop()]
            for r, c in group:  # group grows as it is read
                near = left & {(1 - r, c), (r, c - 1), (r, c + 1)}
                left -= near
                group += near
            found.append(group)
        return found

    count = 0
    for row, col in open_blocks:
        groups = find_groups((row, col))
        if len(groups) == 3:
            count += 1
    return count
