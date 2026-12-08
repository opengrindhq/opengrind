def number_ways(hats: list[list[int]]) -> int:
    n = len(hats)
    taken = set()

    def place(person):
        if person == n:
            return 1
        total = 0
        for hat in hats[person]:
            if hat not in taken:
                taken.add(hat)
                total += place(person + 1)
                taken.remove(hat)
        return total

    return place(0) % (10**9 + 7)
