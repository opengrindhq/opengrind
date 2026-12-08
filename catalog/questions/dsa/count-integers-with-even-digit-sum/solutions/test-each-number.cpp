class Solution {
public:
    int countEven(int num) {
        int count = 0;
        for (int x = 1; x <= num; x++) {
            int digitSum = 0;
            for (int rest = x; rest > 0; rest /= 10) {
                digitSum += rest % 10;
            }
            if (digitSum % 2 == 0) {
                count++;
            }
        }
        return count;
    }
};
