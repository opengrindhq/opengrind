def reorder_log_files(logs):
    word_logs, number_logs = [], []
    for log in logs:
        text = log.split(" ", 1)[1]
        (number_logs if text[0].isdigit() else word_logs).append(log)
    # Sort by text, then identifier. Number logs are not sorted, so they keep their input order.
    word_logs.sort(key=lambda log: (log.split(" ", 1)[1], log.split(" ", 1)[0]))
    return word_logs + number_logs
