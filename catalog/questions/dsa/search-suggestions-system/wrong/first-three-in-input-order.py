def suggested_products(products: list[str], search_word: str) -> list[list[str]]:
    # Wrong on purpose: the first three matches in the order they were given, not alphabetical.
    answer = []
    for end in range(1, len(search_word) + 1):
        prefix = search_word[:end]
        answer.append([name for name in products if name.startswith(prefix)][:3])
    return answer
