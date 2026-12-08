def sort_jumbled(mapping: list[int], nums: list[int]) -> list[int]:
    def mapped(x: int) -> int:
        return int("".join(str(mapping[int(d)]) for d in str(x)))

    # sorted() is stable, so numbers with the same new value keep their input order.
    return sorted(nums, key=mapped)
