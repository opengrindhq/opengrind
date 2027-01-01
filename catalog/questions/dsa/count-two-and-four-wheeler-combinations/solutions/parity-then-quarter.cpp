class Solution {
public:
    int countCombinations(int wheels) {
        int spare = wheels % 2;
        if (spare != 0) return 0;
        int mostFours = wheels / 4;
        int ways = mostFours + 1;
        return ways;
    }
};
