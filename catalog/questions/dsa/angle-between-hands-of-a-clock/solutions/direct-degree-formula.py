def angle_clock(hour: int, minutes: int) -> float:
    minute_angle = minutes * 6.0
    hour_angle = (hour % 12) * 30.0 + minutes * 0.5
    gap = abs(hour_angle - minute_angle)
    return min(gap, 360.0 - gap)
