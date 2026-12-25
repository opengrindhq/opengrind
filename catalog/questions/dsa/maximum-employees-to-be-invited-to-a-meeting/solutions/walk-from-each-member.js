function maximumInvitations(favorite) {
  const n = favorite.length;
  // longest[v] is the longest line that ends at v and counts v itself. It stays 0 unless v is in a pair.
  const longest = new Array(n).fill(0);
  let bestRing = 0;
  for (let start = 0; start < n; start++) {
    let cur = start;
    const seen = new Set([start]);
    while (favorite[favorite[cur]] !== cur && !seen.has(favorite[cur])) {
      cur = favorite[cur];
      seen.add(cur);
    }
    const length = seen.size;
    if (favorite[favorite[cur]] === cur) longest[cur] = Math.max(longest[cur], length);
    else if (favorite[cur] === start) bestRing = Math.max(bestRing, length);
  }
  let pairTotal = 0;
  for (const line of longest) pairTotal += line;
  return Math.max(bestRing, pairTotal);
}
