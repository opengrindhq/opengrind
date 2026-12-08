def reorder_log_files(logs):
    word_logs = [log for log in logs if not log.split(" ", 1)[1][0].isdigit()]
    number_logs = [log for log in logs if log.split(" ", 1)[1][0].isdigit()]
    word_logs.sort(key=lambda log: log.split(" ", 1)[1])
    return word_logs + number_logs
