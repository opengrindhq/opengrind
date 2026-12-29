function digArtifacts(n, artifacts, dig) {
  const dug = new Set();
  for (const [r, c] of dig) dug.add(r * n + c);
  let count = 0;
  for (const [r1, c1, r2, c2] of artifacts) {
    let whole = true;
    for (let r = r1; r <= r2 && whole; r++)
      for (let c = c1; c <= c2 && whole; c++)
        if (!dug.has(r * n + c)) whole = false;
    if (whole) count++;
  }
  return count;
}
