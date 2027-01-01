class Solution {
public:
    int countCombinations(int wheels) {
        int ways = 0;
        for (int fours = 0; fours <= wheels / 4; fours++) {
            int used = 4 * fours;
            int left = wheels - used;
            int twos = left / 2;
            int spare = left - 2 * twos;
            if (spare == 0) ways++;
        }
        return ways;
    }
};
