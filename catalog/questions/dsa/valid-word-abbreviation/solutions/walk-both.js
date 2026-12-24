function validWordAbbreviation(word, abbr) {
  let i = 0;
  let j = 0;
  while (j < abbr.length) {
    const c = abbr[j];
    if (c >= "0" && c <= "9") {
      if (c === "0") return false;
      let count = 0;
      while (j < abbr.length && abbr[j] >= "0" && abbr[j] <= "9") {
        count = count * 10 + Number(abbr[j]);
        j++;
      }
      i += count;
    } else {
      if (i >= word.length || word[i] !== c) return false;
      i++;
      j++;
    }
  }
  return i === word.length;
}
