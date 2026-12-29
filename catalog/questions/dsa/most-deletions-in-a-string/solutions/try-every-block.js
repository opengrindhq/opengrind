function maxDeleteOperations(s) {
  function mostFrom(left) {
    let best = 1; // delete everything that is left
    for (let size = 1; size <= Math.floor(left.length / 2); size++) {
      const block = left.slice(0, size);
      if (block === left.slice(size, 2 * size)) {
        const rest = left.slice(size);
        const after = mostFrom(rest);
        best = Math.max(best, 1 + after);
      }
    }
    return best;
  }

  const most = mostFrom(s);
  return most;
}
