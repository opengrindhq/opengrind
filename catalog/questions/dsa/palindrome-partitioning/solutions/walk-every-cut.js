function partition(s) {
  const result = [];
  const current = []; // the pieces taken so far, shared by every call

  function walk(start) {
    if (start === s.length) {
      const cut = current.slice(); // a copy: current keeps changing
      result.push(cut);
      return;
    }
    for (let end = start + 1; end <= s.length; end++) {
      const piece = s.slice(start, end);
      const mirrored = piece.split("").reverse().join("");
      if (piece === mirrored) {
        current.push(piece);
        walk(end);
        current.pop();
      }
    }
  }

  walk(0);
  return result;
}
