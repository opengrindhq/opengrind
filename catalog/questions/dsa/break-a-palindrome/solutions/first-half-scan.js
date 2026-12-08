function breakPalindrome(palindrome) {
  const n = palindrome.length;
  if (n === 1) return "";
  const letters = palindrome.split("");
  // The first letter in the first half that is not a: changing it makes the word smaller at the earliest spot.
  for (let i = 0; i < Math.floor(n / 2); i++) {
    if (letters[i] !== "a") {
      letters[i] = "a";
      return letters.join("");
    }
  }
  // Every letter in the first half is a, so the only change that works is at the end.
  letters[n - 1] = "b";
  return letters.join("");
}
