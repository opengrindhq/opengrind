const KEYPAD = ["", "", "abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"];

function letterCombinations(digits) {
  const words = [];
  if (digits.length === 0) return words;
  function choose(position, word) {
    if (position === digits.length) {
      words.push(word.join(""));
      return;
    }
    const letters = KEYPAD[Number(digits[position])];
    for (const letter of letters) {
      word.push(letter);
      choose(position + 1, word);
      word.pop();
    }
  }
  choose(0, []);
  return words;
}
