function reorderLogFiles(logs) {
  const wordLogs = [], numberLogs = [];
  for (const log of logs) {
    const text = log.slice(log.indexOf(" ") + 1); // everything after the identifier
    const first = text[0];
    if (first >= "0" && first <= "9") numberLogs.push(log);
    else wordLogs.push(log);
  }
  const key = (log) => {
    const space = log.indexOf(" ");
    const identifier = log.slice(0, space), text = log.slice(space + 1);
    return [text, identifier];
  };
  const ordered = [...wordLogs].sort((a, b) => {
    const [textA, idA] = key(a), [textB, idB] = key(b);
    // The text decides, the identifier breaks ties.
    if (textA !== textB) return textA < textB ? -1 : 1;
    return idA < idB ? -1 : 1;
  });
  const joined = ordered.concat(numberLogs); // the number lines were never sorted
  return joined;
}
