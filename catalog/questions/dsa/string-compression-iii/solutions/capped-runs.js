/**
 * @param {string} word
 * @return {string}
 */
function compressedString(word) {
  let out = '';
  let i = 0;
  while (i < word.length) {
    const letter = word[i];
    let run = 0;
    // A chunk holds at most nine letters, so a longer stretch is split across chunks.
    while (i < word.length && word[i] === letter && run < 9) {
      i++;
      run++;
    }
    out += run + letter;
  }
  return out;
}
