const ONES = ["", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine"];
const TEENS = ["Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen",
  "Seventeen", "Eighteen", "Nineteen"];
const TENS = ["", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"];
const VALUES = [1000000000, 1000000, 1000];
const SCALES = ["Billion", "Million", "Thousand"];

function belowThousand(n) {
  const hundreds = Math.floor(n / 100);
  const tail = n % 100;
  const tens = Math.floor(tail / 10);
  const ones = tail % 10;
  const words = [];
  if (hundreds > 0) words.push(ONES[hundreds], "Hundred");
  if (tail >= 20) {
    words.push(TENS[tens]);
    if (ones > 0) words.push(ONES[ones]);
  } else if (tail >= 10) {
    words.push(TEENS[ones]);
  } else if (tail > 0) {
    words.push(ONES[ones]);
  }
  const text = words.join(" ");
  return text;
}

function numberToWords(num) {
  if (num === 0) return "Zero";
  const parts = [];
  let rest = num;
  for (let i = 0; i < SCALES.length; i++) {
    const block = Math.floor(rest / VALUES[i]);
    rest %= VALUES[i];
    if (block > 0) {
      const spelled = belowThousand(block);
      const said = spelled + " " + SCALES[i];
      parts.push(said);
    }
  }
  const block = rest;
  if (block > 0) {
    const last = belowThousand(block); // no scale word
    parts.push(last);
  }
  return parts.join(" ");
}
