function groupAnagrams(strs) {
  const sorted = (word) => [...word].sort().join("");
  const groups = [];
  for (const word of strs) {
    let joined = false;
    for (const group of groups) {
      if (sorted(group[0]) === sorted(word)) {
        group.push(word);
        joined = true;
        break;
      }
    }
    if (!joined) groups.push([word]);
  }
  return groups;
}
