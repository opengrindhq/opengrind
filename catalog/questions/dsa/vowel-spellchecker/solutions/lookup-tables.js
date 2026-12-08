function spellchecker(wordlist, queries) {
  const shape = (lower) => [...lower].map((c) => ("aeiou".includes(c) ? "*" : c)).join("");
  const exact = new Set(wordlist);
  const byCase = new Map();
  const byVowels = new Map();
  for (const word of wordlist) {
    const lower = word.toLowerCase();
    if (!byCase.has(lower)) byCase.set(lower, word);
    const key = shape(lower);
    if (!byVowels.has(key)) byVowels.set(key, word);
  }
  return queries.map((query) => {
    const lower = query.toLowerCase();
    if (exact.has(query)) return query;
    if (byCase.has(lower)) return byCase.get(lower);
    const key = shape(lower);
    return byVowels.has(key) ? byVowels.get(key) : "";
  });
}
