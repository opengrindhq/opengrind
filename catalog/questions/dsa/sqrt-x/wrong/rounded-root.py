import math


def my_sqrt(x):
    # Wrong on purpose: rounds the root to the nearest whole number instead of down.
    return round(math.sqrt(x))
