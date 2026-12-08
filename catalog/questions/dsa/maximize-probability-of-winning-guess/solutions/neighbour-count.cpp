class Solution {
public:
    int bestGuess(int n, int rival) {
        int below = rival > 1 ? rival - 1 : -1;
        int above = rival < n ? n - rival : -1;
        if (below < 0 && above < 0) return 1;
        return below >= above ? rival - 1 : rival + 1;
    }
};
