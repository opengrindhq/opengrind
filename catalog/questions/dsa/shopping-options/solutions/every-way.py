def count_options(pants: list[int], shirts: list[int], shoes: list[int], skirts: list[int], budget: int) -> int:
    ways = 0
    for p in pants:
        for s in shirts:
            for h in shoes:
                for k in skirts:
                    total = p + s + h + k
                    if total <= budget:
                        ways += 1
    return ways
