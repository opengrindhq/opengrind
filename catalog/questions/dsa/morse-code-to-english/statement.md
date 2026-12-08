A message is written in Morse code. Each letter or digit becomes a short run of dots and dashes. The code string holds one such group per character, with a single space between groups. Decode it.

The table, for the 36 characters in order: a `.-`, b `-...`, c `-.-.`, d `-..`, e `.`, f `..-.`, g `--.`, h `....`, i `..`, j `.---`, k `-.-`, l `.-..`, m `--`, n `-.`, o `---`, p `.--.`, q `--.-`, r `.-.`, s `...`, t `-`, u `..-`, v `...-`, w `.--`, x `-..-`, y `-.--`, z `--..`, 0 `-----`, 1 `.----`, 2 `..---`, 3 `...--`, 4 `....-`, 5 `.....`, 6 `-....`, 7 `--...`, 8 `---..`, 9 `----.`.

Return the decoded string of lowercase letters and digits.

## Constraints

- `1 <= len(code) <= 500000`
- `code` holds only dots, dashes and single spaces
- Every group between spaces is one of the 36 codes in the table
