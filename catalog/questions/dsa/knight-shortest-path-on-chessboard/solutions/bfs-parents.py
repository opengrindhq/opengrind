MOVES = [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)]


class KnightRoutes:
    def __init__(self, rows, cols):
        self.rows = rows
        self.cols = cols

    def shortest_length(self, start, target):
        dist, _ = self._search(start)
        return dist[target]

    def shortest_path(self, start, target):
        dist, parents = self._search(start)
        if dist[target] < 0:
            return []
        path = [target]
        while path[-1] != start:
            path.append(parents[path[-1]][0])
        return path[::-1]

    def all_shortest_paths(self, start, target):
        dist, parents = self._search(start)
        result = []
        if dist[target] >= 0:
            self._walk(start, target, [], parents, result)
        return result

    def _walk(self, start, square, backward, parents, result):
        backward.append(square)
        if square == start:
            result.append(backward[::-1])
        else:
            for p in parents[square]:
                self._walk(start, p, backward, parents, result)
        backward.pop()

    def _search(self, start):
        size = self.rows * self.cols
        dist = [-1] * size
        parents = [[] for _ in range(size)]
        dist[start] = 0
        queue = [start]
        head = 0
        while head < len(queue):
            square = queue[head]
            head += 1
            r, c = divmod(square, self.cols)
            moves = dist[square] + 1
            for dr, dc in MOVES:
                nr, nc = r + dr, c + dc
                if 0 <= nr < self.rows and 0 <= nc < self.cols:
                    nxt = nr * self.cols + nc
                    if dist[nxt] == -1:
                        dist[nxt] = moves
                        parents[nxt].append(square)
                        queue.append(nxt)
                    elif dist[nxt] == moves:
                        parents[nxt].append(square)
        return dist, parents
