def is_robot_bounded(instructions: str) -> bool:
    # Wrong on purpose: treats any turn at all as proof that the robot is trapped in a loop.
    return "L" in instructions or "R" in instructions
