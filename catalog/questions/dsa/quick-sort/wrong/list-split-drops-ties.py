def quick_sort(nums: list[int]) -> list[int]:
    def sort(a):
        if len(a) <= 1:
            return a
        pivot = a[-1]
        smaller = [x for x in a[:-1] if x < pivot]
        larger = [x for x in a[:-1] if x > pivot]
        return sort(smaller) + [pivot] + sort(larger)

    return sort(nums)
