## Rescan the list on every question

The simplest correct idea walks the whole list for each question. Keep the last place of each word seen so far. When `word1` appears, measure the gap to the last `word2`, and the other way round. The smallest gap seen is the answer. This is correct, and easy to write, but each question costs O(n) time with n up to 30,000 words. With up to 5,000 questions, that is far too much work.

## Keep each word's places and walk two lists

Do the expensive reading once, when the list arrives. For each word, record the places where it appears, in increasing order. Each word's places form a sorted list.

To answer a question, walk the two sorted lists side by side. Compare the current place of each word, and keep the smallest gap. Then move on from whichever place is earlier, because its closest partner is either already measured or lies further on. The closest pair of places always sits next to each other in the merged order, so this finds it.

Take `["plum", "fig", "pear", "fig", "kiwi", "plum"]` and the question `fig` and `plum`. The places are fig: 1, 3 and plum: 0, 5. Compare 1 with 0: gap 1, and 0 is earlier, so move on in plum's list. Compare 1 with 5: gap 4, and 1 is earlier, so move on in fig's list. Compare 3 with 5: gap 2, and 3 is earlier, so move on. Fig's list is done. The best gap is 1.

Each question walks two lists of length a and b, so it costs O(a + b). Building the lists costs O(n) once. The space is O(n).
