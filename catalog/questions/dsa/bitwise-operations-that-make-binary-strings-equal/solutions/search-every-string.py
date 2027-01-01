from collections import deque


def make_strings_equal(s: str, target: str) -> bool:
    n = len(s)
    reached = {s}
    waiting = deque([s])
    while waiting:
        current = waiting.popleft()
        if current == target:
            return True
        for i in range(n):
            for j in range(n):
                if i == j:
                    continue
                bits = list(current)
                bits[i] = "1" if "1" in (current[i], current[j]) else "0"  # OR
                bits[j] = "1" if current[i] != current[j] else "0"  # XOR
                moved = "".join(bits)
                if moved not in reached:
                    reached.add(moved)
                    waiting.append(moved)
    return False
