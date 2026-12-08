A field stretches from line `1` to line `m` in one direction, and from line `1` to line `n` in the other. The four outer edges are walls, and they can never be removed.

Inside the field there are horizontal fences. Fence `h_fences[i]` runs across the whole field at line `h_fences[i]`. There are also vertical fences: fence `v_fences[i]` runs across the whole field at line `v_fences[i]`. Every fence sits strictly between the walls.

You may remove any fences, including none. Once a fence is removed, the parts of the field on either side of it join into one.

A square field is a region bounded on all four sides by lines that are still standing (walls, or fences you kept). All four sides have the same length, and no standing fence runs through its inside.

Return the largest area of a square field you can form. If no square field can be formed, return `-1`. Because the area can be very large, return it modulo `1000000007`.

## Constraints

- `3 <= m, n <= 10^9`
- `1 <= h_fences.length, v_fences.length <= 600`
- `1 < h_fences[i] < m`
- `1 < v_fences[i] < n`
- No value repeats within `h_fences`, and no value repeats within `v_fences`.
