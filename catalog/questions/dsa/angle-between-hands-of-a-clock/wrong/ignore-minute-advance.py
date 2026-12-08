def angle_clock(hour: int, minutes: int) -> float:
    min_angle = minutes * 6.0
    hour_angle = (hour % 12) * 30.0
    diff = abs(hour_angle - min_angle)
    return min(diff, 360.0 - diff)
