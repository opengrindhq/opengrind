def count_paths(n, edges):
    prime = [True] * (n + 1)
    prime[0] = prime[1] = False
    for i in range(2, int(n ** 0.5) + 1):
        if prime[i]:
            for j in range(i * i, n + 1, i):
                prime[j] = False
    adj = [[] for _ in range(n + 1)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    # Give each piece of non-prime nodes a number and keep its nodes.
    piece_of = [-1] * (n + 1)
    pieces = []
    for s in range(1, n + 1):
        if prime[s] or piece_of[s] != -1:
            continue
        piece = len(pieces)
        piece_of[s] = piece
        pending, members = [s], []
        while pending:
            u = pending.pop()
            members.append(u)
            for w in adj[u]:
                if not prime[w] and piece_of[w] == -1:
                    piece_of[w] = piece
                    pending.append(w)
        pieces.append(members)
    total = 0
    for p in range(1, n + 1):
        if not prime[p]:
            continue
        before = 0  # nodes in the pieces of p already counted
        for w in adj[p]:
            size = 0 if prime[w] else len(pieces[piece_of[w]])
            # Each node of this piece pairs with p itself and with every node counted before.
            partners = 1 + before
            added = size * partners
            total += added
            before += size
    return total
