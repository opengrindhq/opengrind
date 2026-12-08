def query_results(limit, queries):
    # Wrong on purpose: count every color ever painted, even after no ball wears it any more.
    seen = set()
    result = []
    for _, color in queries:
        seen.add(color)
        result.append(len(seen))
    return result
