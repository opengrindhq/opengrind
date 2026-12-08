def bpe_encode(text: str, threshold: int) -> list[int]:
    chars = sorted(set(text))
    ids = {c: i for i, c in enumerate(chars)}
    tokens = [ids[c] for c in text]
    next_id = len(chars)
    while True:
        counts = {}
        first = {}
        for i in range(len(tokens) - 1):
            pair = (tokens[i], tokens[i + 1])
            counts[pair] = counts.get(pair, 0) + 1
            first.setdefault(pair, i)
        if not counts:
            break
        best = max(counts.values())
        if best < threshold:
            break
        pair = min((p for p in counts if counts[p] == best), key=lambda p: first[p])
        merged = []
        i = 0
        while i < len(tokens):
            if i + 1 < len(tokens) and (tokens[i], tokens[i + 1]) == pair:
                merged.append(next_id)
                i += 2
            else:
                merged.append(tokens[i])
                i += 1
        tokens = merged
        next_id += 1
    return tokens
