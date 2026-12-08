def interpret(command: str) -> str:
    # Wrong on purpose: only the empty pairs are decoded, so the al pieces keep their brackets.
    return command.replace("()", "o")
