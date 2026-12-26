def sort_jumbled(mapping: list[int], nums: list[int]) -> list[int]:
    def mapped(x: int) -> int:
        replaced = "".join(str(mapping[int(d)]) for d in str(x))
        value = int(replaced)  # a whole number, so leading zeros are gone
        return value

    # sorted() is stable, so numbers with the same new value keep their input order.
    ordered = sorted(nums, key=mapped)
    return ordered
