## Pattern

Checking each text value for a few fixed shapes, then returning one yes or no flag per row.

## Key insight

Each flag is a test on the whole text. The start and stop checks look only at the two ends. The two motif checks look anywhere in the text, but the letters must sit side by side. Three G letters in a row is a run, not a count of G letters.

## Questions that lead there

1. In the example, sample 3 starts with TGA. Does that make starts_atg 1, and why or why not?
2. Sample 1 ends with TAA. Which letters must sit at the very end for ends_stop to be 1?
3. Sample 2 holds ATAT in the middle of its text. Where can ATAT sit for has_atat to be 1?
4. A sequence reads G, A, G, A, G, A, G. Does it have three G letters in a row? How many G letters does it hold?
5. If a stop codon sits in the middle of a sequence with more letters after it, what does ends_stop say?
6. Sample 4 in the example is CCTTA. What are its last three letters, and is that a stop codon?
7. Does a lowercase atg at the front of a sequence match ATG? What must a test do with capital letters?

## Traps

- **Stop codon in the middle.** They flag a stop codon that has letters after it. Ask: where do the stop codons in sample 1 sit, and do they finish the sequence? Run `stop-codon-inside`.
- **Start codon in the middle.** They flag ATG found after the first letter. Ask: does the start codon in sample 1 sit at the front of its sequence? Run `start-codon-inside`.
- **Counting G letters.** They add up the G letters and flag three or more. Ask: do the G letters in sample 1 sit side by side anywhere? Run `scattered-g`.
- **Lowercase letters.** They use a comparison that ignores case. Ask: is lowercase atg written with the same letters as ATG? Run `lowercase-letters`.

## Prerequisites

- Comparing text values, including prefix and suffix tests.
- CASE expressions that return 1 or 0.
- Case sensitivity in text comparison.
- Sorting a result with ORDER BY.
