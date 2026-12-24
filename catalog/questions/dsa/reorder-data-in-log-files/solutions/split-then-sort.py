def reorder_log_files(logs):
    word_logs, number_logs = [], []
    for log in logs:
        text = log.split(" ", 1)[1]  # everything after the identifier
        first = text[0]
        if first.isdigit():
            number_logs.append(log)
        else:
            word_logs.append(log)

    def key(log):
        identifier, text = log.split(" ", 1)
        sort_key = (text, identifier)  # the text decides, the identifier breaks ties
        return sort_key

    ordered = sorted(word_logs, key=key)
    joined = ordered + number_logs  # the number lines were never sorted
    return joined
