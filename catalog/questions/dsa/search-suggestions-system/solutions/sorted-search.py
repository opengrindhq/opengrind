from bisect import bisect_left


def suggested_products(products: list[str], search_word: str) -> list[list[str]]:
    ordered = sorted(products)
    answer = []
    for end in range(1, len(search_word) + 1):
        prefix = search_word[:end]
        found = []
        i = bisect_left(ordered, prefix)
        while i < len(ordered) and len(found) < 3 and ordered[i].startswith(prefix):
            found.append(ordered[i])
            i += 1
        answer.append(found)
    return answer
