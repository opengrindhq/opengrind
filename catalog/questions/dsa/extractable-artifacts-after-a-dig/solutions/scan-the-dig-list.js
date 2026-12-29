function digArtifacts(n, artifacts, dig) {
  let count = 0;
  for (const [r1, c1, r2, c2] of artifacts) {
    let whole = true;
    for (let r = r1; r <= r2 && whole; r++) {
      for (let c = c1; c <= c2 && whole; c++) {
        let found = false;
        for (let j = 0; j < dig.length && !found; j++)
          if (dig[j][0] === r && dig[j][1] === c) found = true;
        if (!found) whole = false;
      }
    }
    if (whole) count++;
  }
  return count;
}
