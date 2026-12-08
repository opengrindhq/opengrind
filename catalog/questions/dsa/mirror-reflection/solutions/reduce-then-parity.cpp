class Solution {
public:
    int mirrorReflection(int p, int q) {
        // Euclid's algorithm for the greatest common divisor.
        int common = p;
        int rest = q;
        while (rest != 0) {
            int next = common % rest;
            common = rest;
            rest = next;
        }
        // The reduced counts are the widths across and up to the first corner.
        int across = p / common;
        int up = q / common;
        if (across % 2 == 0) return 2;
        if (up % 2 == 0) return 0;
        return 1;
    }
};
