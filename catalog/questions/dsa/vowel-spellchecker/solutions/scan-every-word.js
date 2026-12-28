function shapeOf(word) {
  return [...word.toLowerCase()].map((c) => ("aeiou".includes(c) ? "*" : c)).join("");
}

function spellchecker(wordlist, queries) {
  const answer = [];
  for (const query of queries) {
    let pick = "";
    for (let i = 0; i < wordlist.length; i++) {
      if (wordlist[i] === query) {
        pick = wordlist[i];
        break;
      }
    }
    if (pick === "") {
      for (let j = 0; j < wordlist.length; j++) {
        if (wordlist[j].toLowerCase() === query.toLowerCase()) {
          pick = wordlist[j];
          break;
        }
      }
    }
    if (pick === "") {
      for (let k = 0; k < wordlist.length; k++) {
        if (shapeOf(wordlist[k]) === shapeOf(query)) {
          pick = wordlist[k];
          break;
        }
      }
    }
    answer.push(pick);
  }
  return answer;
}
