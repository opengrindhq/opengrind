def max_points(points: list[list[int]]) -> int:
    done = [0, 0, 0]  # best total so far that ends on each activity
    for row in points:
        done = [row[j] + max(done[k] for k in range(3) if k != j) for j in range(3)]
    return max(done)
