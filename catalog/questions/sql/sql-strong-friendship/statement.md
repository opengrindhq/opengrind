A school keeps a list of friendships between pupils. Each row of `classmate_ties` says that the pupils with ids `pupil_a` and `pupil_b` are friends. Neither id is ever NULL, and no row links a pupil to themselves.

Friendship is mutual, so the order of the two ids does not matter. The same friendship may be stored more than once, in either order. It is still one friendship.

Two pupils share a friend when a third pupil is a friend of both. Find every pair of pupils who are friends with each other and share at least three friends. Count each shared friend once.

## Output

Three columns: `pupil_low`, `pupil_high`, `shared_friends`. They hold the smaller id of the pair, the larger id, and the number of friends the two share. Each pair appears once. Order the rows by `pupil_low`, then by `pupil_high`, both ascending.
