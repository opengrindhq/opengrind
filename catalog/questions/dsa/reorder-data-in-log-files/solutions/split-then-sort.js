function reorderLogFiles(logs) {
  const words = [], numbers = [];
  for (const log of logs) {
    const first = log[log.indexOf(" ") + 1];
    (first >= "0" && first <= "9" ? numbers : words).push(log);
  }
  words.sort((a, b) => {
    const sa = a.indexOf(" "), sb = b.indexOf(" ");
    const textA = a.slice(sa + 1), textB = b.slice(sb + 1);
    if (textA !== textB) return textA < textB ? -1 : 1;
    const idA = a.slice(0, sa), idB = b.slice(0, sb);
    return idA < idB ? -1 : 1;
  });
  return words.concat(numbers);
}
