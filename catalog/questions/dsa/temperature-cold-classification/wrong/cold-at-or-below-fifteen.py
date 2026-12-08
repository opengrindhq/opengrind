def classify(temperature: int) -> str:
    # Wrong on purpose: a reading of exactly 15 is counted as cold.
    return 'Cold' if temperature <= 15 else 'Not Cold'
