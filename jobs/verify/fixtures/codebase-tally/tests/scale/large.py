def many_questions(rng):
    """60,000 words from a vocabulary of 2,000, then 20,000 counts."""
    words = [f"w{i}" for i in range(2000)]
    calls, inputs = ["Tally"], [[]]
    for _ in range(60000):
        calls.append("add")
        inputs.append([words[rng.int(0, len(words) - 1)]])
    for _ in range(20000):
        calls.append("count")
        inputs.append([words[rng.int(0, len(words) - 1)]])
    return {"calls": calls, "inputs": inputs}
