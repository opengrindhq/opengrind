class Solution {
public:
    int countCombinations(int wheels) {
        if (wheels % 2 != 0) return 0;
        return wheels / 4 + 1;
    }
};
