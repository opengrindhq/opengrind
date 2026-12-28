function doesAliceWin(s) {
  // Who wins with `rest` left and `mover` to move, when both play as well as they can.
  function winner(rest, mover) {
    const other = mover === "Alice" ? "Bob" : "Alice";
    const parity = mover === "Alice" ? 1 : 0;
    for (let start = 0; start < rest.length; start++) {
      let held = 0; // vowels in rest[start..end]
      for (let end = start; end < rest.length; end++) {
        if ("aeiou".includes(rest[end])) held++;
        if (held % 2 === parity) {
          const after = rest.slice(0, start) + rest.slice(end + 1);
          if (winner(after, other) === mover) return mover;
        }
      }
    }
    return other;
  }

  return winner(s, "Alice") === "Alice";
}
