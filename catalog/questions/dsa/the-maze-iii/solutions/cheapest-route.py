import heapq


def shortest_instructions(maze, ball, hole):
    rows, cols = len(maze), len(maze[0])
    target = tuple(hole)
    # Each state is (distance, letters, cell); the queue takes the shortest, then the smallest letters.
    best = {tuple(ball): (0, "")}
    heap = [(0, "", tuple(ball))]
    while heap:
        dist, letters, (r, c) = heapq.heappop(heap)
        if best[(r, c)] != (dist, letters):
            continue
        if (r, c) == target:
            return letters
        for letter, dr, dc in (("d", 1, 0), ("l", 0, -1), ("r", 0, 1), ("u", -1, 0)):
            nr, nc, cells = r, c, 0
            while 0 <= nr + dr < rows and 0 <= nc + dc < cols and maze[nr + dr][nc + dc] == 0:
                nr, nc = nr + dr, nc + dc
                cells += 1
                # Rolling over the hole drops the ball in it, so the roll ends there.
                if (nr, nc) == target:
                    break
            if cells == 0:
                continue
            state = (dist + cells, letters + letter)
            if (nr, nc) not in best or state < best[(nr, nc)]:
                best[(nr, nc)] = state
                heapq.heappush(heap, (state[0], state[1], (nr, nc)))
    return "impossible"
