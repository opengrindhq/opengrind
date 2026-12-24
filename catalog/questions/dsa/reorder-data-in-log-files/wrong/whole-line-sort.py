def reorder_log_files(logs):
    word_logs = [log for log in logs if not log.split(" ", 1)[1][0].isdigit()]
    number_logs = [log for log in logs if log.split(" ", 1)[1][0].isdigit()]
    ordered = sorted(word_logs)  # compares the identifiers first
    result = []
    for log in ordered:
        identifier, text = log.split(" ", 1)
        result.append(log)
    return result + number_logs
