def interpret(command: str) -> str:
    # Wrong on purpose: every bracket is removed, so an empty pair disappears instead of becoming o.
    return command.replace("(", "").replace(")", "")
