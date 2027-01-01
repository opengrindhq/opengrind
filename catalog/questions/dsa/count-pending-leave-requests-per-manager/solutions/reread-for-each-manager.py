def count_pending(managers: list[str], statuses: list[str]) -> list[str]:
    names = sorted(set(managers))
    answer: list[str] = []
    for name in names:
        pending = 0
        for manager, status in zip(managers, statuses):
            if manager == name and status == "pending":
                pending += 1
        answer.append(f"{name}:{pending}")
    return answer
