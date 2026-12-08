## Search the chain for each query

For each query `[u, v]`, walk the prerequisite arrows from course `u`, marking each course as it is reached. If course `v` is reached, the answer is true. Start afresh for every query.

This is correct, since a walk from `u` to `v` is exactly a chain of prerequisites. But each query can walk up to every course and every arrow, and there are up to 10,000 queries. That repeats a lot of work. At the largest limits it is far too slow.

## Table of every pair

Keep a yes or no for every ordered pair of courses. Start with the direct prerequisites marked yes. Then let each course `m` in turn act as a middle stop. Whenever `u` reaches `m` and `m` reaches `v`, mark `u` reaching `v`.

After every course has been a middle stop, the table holds every chain. Each query is one lookup. The table costs O(num_courses³) time and O(num_courses²) space. The queries add O(1) each.

Walk through the first example, with 4 courses, arrows `0 → 1` and `1 → 2`, and queries `[0, 2]`, `[2, 0]` and `[3, 1]`. The direct pairs are `0 → 1` and `1 → 2`. When course 1 is the middle stop, 0 reaches 1 and 1 reaches 2, so the table marks `0 → 2`. The query `[0, 2]` is true, `[2, 0]` is false, and `[3, 1]` is false, since course 3 has no links at all.
