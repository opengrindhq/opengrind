function validWordAbbreviation(word, abbr) {
  let i = 0;
  let j = 0;
  while (j < abbr.length) {
    if (abbr[j] >= "0" && abbr[j] <= "9") {
      if (abbr[j] === "0") return false;
      let count = 0;
      while (j < abbr.length && abbr[j] >= "0" && abbr[j] <= "9") {
        count = count * 10 + Number(abbr[j]);
        j++;
      }
      i += count;
    } else {
      if (i >= word.length || word[i] !== abbr[j]) return false;
      i++;
      j++;
    }
  }
  return i === word.length;
}
