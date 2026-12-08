def suggested_products(products: list[str], search_word: str) -> list[list[str]]:
    answer = []
    for end in range(1, len(search_word) + 1):
        prefix = search_word[:end]
        matches = sorted(name for name in products if name.startswith(prefix))
        answer.append(matches[:3])
    return answer
