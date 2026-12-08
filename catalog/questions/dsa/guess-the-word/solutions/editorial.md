## Guess the word that splits the rest best

Every reply narrows the list. If the secret matches a guess in `r` places, the secret must match that guess in exactly `r` places too, so only the candidates with that same count survive. The question is which guess to make, and the answer is the one that leaves the least in the worst case.

For each candidate `g`, count how many candidates would reply each number from 0 to 6 if `g` were guessed. Take the biggest of those counts: that is the worst reply, the group still open after the worst outcome. Guess the candidate with the smallest worst reply, then keep only the words matching it in exactly the reply's places. A reply of 6 means the secret was guessed, so the loop ends.

On `stream`, `planet`, `garden` with secret `planet`, the worst case of each guess is: `stream` leaves one word in its worst reply, `planet` leaves one, and `garden` leaves two. `stream` comes first among the best, so it is guessed. Its reply for the secret is 0, which keeps only `planet`, and the next guess is the secret.

Each round scans the candidates twice with a nested loop, so one round is O(n²) for n words, at most a hundred. Each round removes at least the guessed word, and choosing by the worst reply usually removes far more, which is why a hundred words fit inside the limit of ten on these tests.
