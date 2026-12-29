def min_time_to_publish_comics(comics: int, printing: list[int], binders: int, minutes: int) -> int:
    # Wrong on purpose: each comic goes to the printer that is idle first, however slow that printer is.
    printers = range(len(printing))
    printer_free = [0] * len(printing)
    printed = []
    for j in range(comics):
        printer = min(printers, key=lambda i: printer_free[i])
        began = printer_free[printer]
        ready = began + printing[printer]
        # What the right rule would pick. Only the pictures use it.
        best = min(printers, key=lambda i: (printer_free[i] + printing[i], printing[i]))
        best_began = printer_free[best]
        best_ready = best_began + printing[best]
        printer_free[printer] = ready
        printed.append(ready)
    printed.sort()
    finish = []
    for k in range(comics):
        free_at = finish[k - binders] if k >= binders else 0
        finish.append(max(printed[k], free_at) + minutes)
    return finish[-1]
