function longestRepeating(s, queryCharacters, queryIndices) {
  const chars = Array.from(s);
  const n = chars.length;
  const answers = [];
  for (let q = 0; q < queryIndices.length; q++) {
    chars[queryIndices[q]] = queryCharacters[q];
    let start = 0; // where the run being read began
    let longest = 0;
    let longestStart = 0, longestEnd = 0;
    for (let j = 0; j < n; j++) {
      if (j > 0 && chars[j] !== chars[j - 1]) start = j;
      if (j - start + 1 > longest) {
        longest = j - start + 1;
        longestStart = start;
        longestEnd = j;
      }
    }
    answers.push(longest);
  }
  return answers;
}
