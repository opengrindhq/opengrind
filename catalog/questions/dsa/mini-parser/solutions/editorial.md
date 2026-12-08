## Split the inside at top-level commas, then recurse

If the text starts with `[`, take what lies between the outer brackets and cut it at each comma that is not inside a nested bracket. Each piece is a complete smaller encoding, so parse each one the same way. A piece without a bracket is a plain integer.

Every level copies and scans its own text, and the text of a deep list is scanned once for each level above it. The time is O(n · d) for nesting depth d. That is fine for shallow text, but it grows with depth.

## Read left to right, keeping the open lists

Read the text once. Keep a stack of the lists that are still open. An opening bracket creates a new list and pushes it. A digit or a minus sign adds to the number being read. A comma or a closing bracket attaches the finished number, if any, to the list on top. A closing bracket then pops that list and attaches it to the list below, or returns it if the stack is empty.

Each character is read once, so the time is O(n). The stack holds one entry per open bracket, so the space is O(d) besides the result itself.

On `[1,-2,[3,[4]]]`, the stack holds these lists in turn: the outer list opens, then `1` and `-2` attach to it. The next list opens and holds `3`. The list with `4` opens inside it, and when its closing bracket comes, it attaches to the list that holds `3`. Then that list closes and attaches to the outer list. The last bracket pops the outer list, which is returned.
