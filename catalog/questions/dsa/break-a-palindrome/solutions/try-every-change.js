function breakPalindrome(palindrome) {
  const n = palindrome.length;
  if (n === 1) return "";

  const isPalindrome = (text) => text === text.split("").reverse().join("");

  let best = null;
  for (let i = 0; i < n; i++) {
    // The smallest valid word that a change at position i can give.
    let here = null;
    for (const letter of "abcdefghijklmnopqrstuvwxyz") {
      if (letter === palindrome[i]) continue;
      const candidate = palindrome.slice(0, i) + letter + palindrome.slice(i + 1);
      if (!isPalindrome(candidate) && (here === null || candidate < here)) here = candidate;
    }
    if (here !== null && (best === null || here < best)) best = here;
  }
  return best !== null ? best : "";
}
