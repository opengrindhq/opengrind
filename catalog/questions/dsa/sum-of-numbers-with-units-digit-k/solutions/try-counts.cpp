class Solution {
public:
    int minimumNumbers(int num, int k) {
        if (num == 0) {
            return 0;
        }
        int smallest = k == 0 ? 10 : k;
        for (int count = 1; count <= 10; count++) {
            int digit = count * k % 10;  // the last digit of any total that count numbers make
            int least = count * smallest;  // the smallest total they make
            if (digit == num % 10 && least <= num) {
                return count;
            }
        }
        return -1;
    }
};
