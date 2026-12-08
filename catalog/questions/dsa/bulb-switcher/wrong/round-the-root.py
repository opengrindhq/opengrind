import math


def bulb_switch(n):
    # Wrong on purpose: rounds the root to the nearest whole number instead of down.
    return round(math.sqrt(n))
