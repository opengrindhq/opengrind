const KEYPAD = ["", "", "abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"];

function letterCombinations(digits) {
  const words = [];
  if (digits.length === 0) return words;
  const word = [];
  function choose(position) {
    if (position === digits.length) {
      words.push(word.join(""));
      return;
    }
    for (const letter of KEYPAD[Number(digits[position])]) {
      word.push(letter);
      choose(position + 1);
      word.pop();
    }
  }
  choose(0);
  return words;
}
