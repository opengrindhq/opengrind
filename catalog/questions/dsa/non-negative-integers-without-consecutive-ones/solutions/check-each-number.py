def find_integers(n: int) -> int:
    count = 0
    for x in range(n + 1):
        shifted = x >> 1
        clash = x & shifted  # a 1 here means x has two 1s side by side
        if clash == 0:
            count += 1
    return count
