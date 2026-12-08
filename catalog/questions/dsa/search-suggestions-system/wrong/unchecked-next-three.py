from bisect import bisect_left


def suggested_products(products: list[str], search_word: str) -> list[list[str]]:
    # Wrong on purpose: reads three names from the search point without checking that they match.
    ordered = sorted(products)
    answer = []
    for end in range(1, len(search_word) + 1):
        prefix = search_word[:end]
        start = bisect_left(ordered, prefix)
        answer.append(ordered[start:start + 3])
    return answer
