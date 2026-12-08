## Collect the vowels, reverse them, put them back

Read the string once and write down its vowels in order. Reverse that list. Then read the string again, copying each character, except that every vowel is replaced by the next vowel from the reversed list. This takes O(n) time. The list of vowels can be as long as the string, so it uses O(n) extra space.

## Swap vowels from both ends

Put the characters in an array so they can be swapped. Start one pointer at the left end and one at the right. Move the left pointer right until it stops on a vowel, and the right pointer left until it stops on a vowel. If the pointers have not met, swap the two vowels and move both pointers one step inward. Repeat until the pointers meet.

Take `s = "hello world"`. Its vowels are at positions 1, 4 and 7, holding e, o and o:

| Step | Left pointer | Right pointer | Action |
|---|---|---|---|
| 1 | 1 (e) | 7 (o) | swap them, then move to positions 2 and 6 |
| 2 | 4 (o) | 4 (o) | the pointers meet on a vowel; stop |

The vowels now read o, o, e, so the answer is `hollo werld`.

Each character is passed by a pointer at most once, so this is O(n) time. It swaps inside the array, so it uses O(1) extra space beyond that array.
