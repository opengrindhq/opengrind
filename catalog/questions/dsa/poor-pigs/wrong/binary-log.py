import math


def poor_pigs(buckets: int, minutes_to_die: int, minutes_to_test: int) -> int:
    if buckets <= 1:
        return 0
    return math.ceil(math.log2(buckets))
