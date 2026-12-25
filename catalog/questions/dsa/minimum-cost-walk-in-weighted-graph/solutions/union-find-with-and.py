def minimum_cost(n: int, edges: list[list[int]], query: list[list[int]]) -> list[int]:
    # Every weight is below 2^17, so ANDing a weight into 17 set bits gives that weight.
    all_bits = (1 << 17) - 1
    parent = list(range(n))
    # cost[root] is the AND of every link weight inside that root's piece of stations.
    cost = [all_bits] * n

    def root(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for u, v, w in edges:
        ru, rv = root(u), root(v)
        if ru != rv:
            parent[ru] = rv
            merged = cost[ru] & cost[rv] & w
        else:
            merged = cost[rv] & w
        cost[rv] = merged
    answers = []
    for s, t in query:
        rs, rt = root(s), root(t)
        # A walk exists only inside one piece, and it can use every link of that piece.
        answers.append(cost[rs] if rs == rt else -1)
    return answers
