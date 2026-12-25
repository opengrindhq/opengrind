class Solution {
public:
    int mirrorReflection(int p, int q) {
        // Euclid's algorithm: the leftover of each division replaces the larger number.
        int common = p;
        int rest = q;
        while (rest != 0) {
            int leftover = common % rest;
            common = rest;
            rest = leftover;
        }
        // The reduced counts are the trips across and the rooms up to the first corner.
        int across = p / common;
        int up = q / common;
        if (across % 2 == 0) return 2;
        if (up % 2 == 0) return 0;
        return 1;
    }
};
