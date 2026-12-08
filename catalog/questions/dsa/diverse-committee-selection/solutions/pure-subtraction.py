def count_committees(men: int, women: int) -> int:
    def choose3(n: int) -> int:
        return n * (n - 1) * (n - 2) // 6

    return choose3(men + women) - choose3(men) - choose3(women)
