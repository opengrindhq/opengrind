class Solution {
public:
    int minCuts(int cakes, int people) {
        // Measure each cake as `people` slices, so each person gets `cakes` slices.
        int cuts = 0;
        int into = 0; // how many slices into a cake the last share ended
        for (int person = 1; person <= people; person++) {
            into = (into + cakes) % people; // at most 2 * 10^9, which fits in 32 bits
            if (into != 0) {
                cuts++;
            }
        }
        return cuts;
    }
};
