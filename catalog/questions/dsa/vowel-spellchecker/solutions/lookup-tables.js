function shapeOf(lower) {
  return [...lower].map((c) => ("aeiou".includes(c) ? "*" : c)).join("");
}

function spellchecker(wordlist, queries) {
  const exact = new Set(wordlist);
  const byCase = new Map();
  const byVowels = new Map();
  for (const word of wordlist) {
    const lower = word.toLowerCase();
    const shape = shapeOf(lower);
    if (!byCase.has(lower)) byCase.set(lower, word);
    if (!byVowels.has(shape)) byVowels.set(shape, word);
  }
  const answer = [];
  for (const query of queries) {
    const queryLower = query.toLowerCase();
    const queryShape = shapeOf(queryLower);
    let pick = "";
    if (exact.has(query)) {
      pick = query;
    } else if (byCase.has(queryLower)) {
      pick = byCase.get(queryLower);
    } else if (byVowels.has(queryShape)) {
      pick = byVowels.get(queryShape);
    }
    answer.push(pick);
  }
  return answer;
}
