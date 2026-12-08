A school keeps a list of friendships between pupils. Each row of `classmate_ties` says that two pupils are friends. `pupil_a` and `pupil_b` are pupil ids. Neither is ever NULL, and no row links a pupil to themselves. Friendship is mutual, so the order of the two ids in a row does not matter. The same friendship may be listed more than once, in either order, and it still counts as one friendship.

Two pupils share a friend when some third pupil is a friend of both of them. Return each pair of pupils who are friends with each other and who share at least three friends. Count every shared friend once, however many rows mention that friend. A pair that shares only two friends is left out. A pair that shares three or more friends but who are not friends with each other is also left out.

For each pair you return, give the smaller pupil id as `pupil_low`, the larger as `pupil_high`, and the number of shared friends as `shared_friends`.

## Output

Three columns: `pupil_low`, `pupil_high`, `shared_friends`. One row for each qualifying pair, ordered by `pupil_low` ascending, then by `pupil_high` ascending. Each pair appears once.
