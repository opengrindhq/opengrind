const ONES = ["", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine"];
const TEENS = ["Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen",
  "Seventeen", "Eighteen", "Nineteen"];
const TENS = ["", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"];

function addBelowThousand(n, words) {
  if (n >= 100) {
    words.push(ONES[Math.floor(n / 100)], "Hundred");
  }
  const rest = n % 100;
  if (rest >= 20) {
    words.push(TENS[Math.floor(rest / 10)]);
    if (rest % 10) words.push(ONES[rest % 10]);
  } else if (rest >= 10) {
    words.push(TEENS[rest - 10]);
  } else if (rest > 0) {
    words.push(ONES[rest]);
  }
}

function numberToWords(num) {
  if (num === 0) return "Zero";
  const values = [1000000000, 1000000, 1000];
  const scales = ["Billion", "Million", "Thousand"];
  const words = [];
  let rest = num;
  for (let i = 0; i < 3; i++) {
    const group = Math.floor(rest / values[i]);
    if (group > 0) {
      addBelowThousand(group, words);
      words.push(scales[i]);
    }
    rest %= values[i];
  }
  if (rest > 0) addBelowThousand(rest, words);
  return words.join(" ");
}
