def count_mixed_containers(container: list[int], timestamp: list[int], limit: list[int]) -> int:
    # Wrong on purpose: reads each container's limits in input order, ignoring timestamps.
    groups = {}
    for c, value in zip(container, limit):
        groups.setdefault(c, []).append(value)
    count = 0
    for seq in groups.values():
        rose = any(b > a for a, b in zip(seq, seq[1:]))
        fell = any(b < a for a, b in zip(seq, seq[1:]))
        if rose and fell:
            count += 1
    return count
