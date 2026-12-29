def min_time_to_publish_comics(comics: int, printing: list[int], binders: int, minutes: int) -> int:
    printer_free = [0] * len(printing)  # the minute each printer is free again
    binder_free = [0] * binders  # the minute each binder is free again
    done = 0
    for j in range(comics):
        # The printer that would finish this comic first. On a tie, either will do.
        printer = 0
        for i in range(len(printing)):
            if printer_free[i] + printing[i] <= printer_free[printer] + printing[printer]:
                printer = i
        began = printer_free[printer]
        ready = began + printing[printer]
        printer_free[printer] = ready
        # The binder that is free first.
        binder = 0
        for b in range(binders):
            if binder_free[b] < binder_free[binder]:
                binder = b
        free_at = binder_free[binder]
        start = max(ready, free_at)
        done = start + minutes
        binder_free[binder] = done
    return done
