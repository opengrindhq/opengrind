def sort_jumbled(mapping: list[int], nums: list[int]) -> list[int]:
    # Wrong on purpose: numbers with the same new value are ordered by their own size, not kept as given.
    def mapped(x: int) -> int:
        replaced = "".join(str(mapping[int(d)]) for d in str(x))
        value = int(replaced)
        return value

    ordered = sorted(nums, key=lambda x: (mapped(x), x))
    return ordered
