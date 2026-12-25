class Solution {
public:
    int countOdds(int low, int high) {
        int count = 0;
        for (int number = low; number <= high; number++) {
            if (number % 2 == 1) {
                count++;
            }
        }
        return count;
    }
};
