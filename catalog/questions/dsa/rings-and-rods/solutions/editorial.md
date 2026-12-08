## Record the colors on each rod

There are only ten rods, so keep ten small records, one per rod. A record needs three yes-or-no facts: has this rod seen red, green, blue? Store those three facts as bits of one number. Red is 1, green is 2 and blue is 4. A rod with all three colors ends with the number 7.

Read the string two characters at a time. The first character is the color, and the second is the rod. Set the matching bit on that rod's record. Setting a bit that is already set changes nothing, so a repeated ring is harmless.

At the end, count the rods whose record is 7.

Take the first example, `R2G2B2R7B7`. Rod 2 gets red, then green, then blue, so it reaches 1 + 2 + 4 = 7. Rod 7 gets red, then blue, so it reaches 1 + 4 = 5. Only rod 2 is 7, so the answer is 1.

The string is read once, and each step does constant work, so the time is O(n) for n rings. The ten records take constant space, so the space is O(1).
