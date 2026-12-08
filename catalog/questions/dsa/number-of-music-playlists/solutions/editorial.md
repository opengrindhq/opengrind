## Try every playlist

Build playlists one play at a time. At each step, try each song the replay rule allows. When a playlist has goal plays, count it if all n songs appear. This follows the rules exactly, so it is correct. But the number of playlists grows as fast as n to the power of goal, so with goal near 100 it can't finish. O(n^goal) time, O(goal) space.

## Table of plays and distinct songs

Only two things matter for the next play: how many plays there are, and how many different songs have been used. Let ways[i][j] be the number of playlists of i plays that use exactly j different songs.

A new play is one of two kinds. A fresh song is one of the n - j + 1 songs not yet used. A replay is one of the j songs already used, except the k most recent distinct ones, so there are j - k choices. That gives

ways[i][j] = ways[i-1][j-1] × (n - j + 1) + ways[i-1][j] × max(j - k, 0)

The answer is ways[goal][n], taken modulo 10^9 + 7 at every step. O(n × goal) time and space.

## Walkthrough

Take n = 2 and goal = 4 with k = 0. Row 1 has ways[1][1] = 2, one song played once. Row 2 has ways[2][1] = 2 (aa and bb) and ways[2][2] = 2 (ab and ba). Row 3 gives ways[3][1] = 2 and ways[3][2] = 2 × 1 + 2 × 2 = 6. Row 4 gives ways[4][2] = 2 + 6 × 2 = 14, the answer.
