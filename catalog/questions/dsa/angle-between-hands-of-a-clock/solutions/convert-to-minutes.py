def angle_clock(hour: int, minutes: int) -> float:
    h_min = (hour % 12) * 5.0 + minutes / 12.0
    diff_min = abs(h_min - minutes)
    angle = diff_min * 6.0
    return min(angle, 360.0 - angle)
