class Solution {
public:
    int minimumNumbers(int num, int k) {
        if (num == 0) {
            return 0;
        }
        int smallest = k == 0 ? 10 : k;
        for (int count = 1; count <= 10; count++) {
            if ((count * k - num) % 10 == 0 && count * smallest <= num) {
                return count;
            }
        }
        return -1;
    }
};
