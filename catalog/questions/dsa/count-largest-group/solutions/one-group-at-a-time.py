def count_largest_group(n: int) -> int:
    sizes = []
    placed = 0
    group = 0
    while placed < n:
        group += 1
        members = []
        for x in range(1, n + 1):
            total = sum(int(digit) for digit in str(x))
            if total == group:
                members.append(x)
        size = len(members)
        sizes.append(size)
        placed += size
    largest = max(sizes)
    count = sizes.count(largest)
    return count
